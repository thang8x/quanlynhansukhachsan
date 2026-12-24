using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>
/// Kiểm tra phụ lục (BR-37, FR-PL-01…06, Q-3D-04/05/07 – analyze/phu-luc-hop-dong API-PL-002) và chuẩn hóa nội dung:
/// trường / phụ cấp trùng mức đang áp dụng bị bỏ; còn lại không có gì ⇒ <c>PHU_LUC_KHONG_CO_THAY_DOI</c>.
/// Dùng khi lập, sửa, trình duyệt phụ lục tay và khi QĐ sinh phụ lục.
/// </summary>
public sealed class KiemTraPhuLuc(IAppDbContext db, ILuongToiThieuVungService toiThieuVung)
{
    /// <param name="hd">HĐ cha đã nạp.</param>
    /// <param name="phuLucId">Phụ lục đang sửa – bỏ qua khi kiểm trùng ngày; null khi tạo.</param>
    /// <returns>Cảnh báo + nội dung chuẩn hóa (phụ cấp chỉ còn dòng khác mức hiện tại).</returns>
    public async Task<(IReadOnlyList<string> CanhBao, PhuLucLenh Lenh)> KiemTraAsync(
        HopDong hd, int? phuLucId, PhuLucLenh lenh, CancellationToken ct)
    {
        if (hd.Loai == LoaiHopDong.ThuViec)
            throw new LoiNghiepVuException(MaLoiHopDong.PhuLucKhongApDungThuViec,
                "Hợp đồng thử việc không lập phụ lục – lập hợp đồng chính thức.");
        if (hd.TrangThai is not (TrangThaiHopDong.HieuLuc or TrangThaiHopDong.DaKy))
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaHieuLuc,
                "Chỉ lập phụ lục cho hợp đồng đang hiệu lực hoặc đã ký.");
        var den = hd.NgayChamDut ?? hd.NgayHetHan ?? DateOnly.MaxValue;
        var tu = hd.TrangThai == TrangThaiHopDong.DaKy ? hd.NgayHieuLuc.AddDays(1) : hd.NgayHieuLuc; // Q-3D-05
        if (lenh.NgayHieuLuc < tu || lenh.NgayHieuLuc > den)
            throw new LoiNghiepVuException(MaLoiHopDong.PhuLucNgoaiThoiHanHd,
                "Ngày hiệu lực phụ lục phải nằm trong thời hạn hợp đồng.");
        if (await db.PhuLucHopDong.AnyAsync(p => p.HopDongId == hd.Id && p.Id != phuLucId
                && p.TrangThai != TrangThaiHopDong.DaHuy && p.NgayHieuLuc == lenh.NgayHieuLuc, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.PhuLucTrungNgayHieuLuc,
                "Hợp đồng đã có phụ lục khác cùng ngày hiệu lực.");
        if (lenh.LuongCoBanMoi is < 0 || lenh.LuongHieuQuaMoi is < 0 || lenh.LuongDongBaoHiemMoi is < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mức lương mới không được âm.");
        if (lenh.LuongCoBanMoi is 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương cơ bản phải lớn hơn 0.");
        var noiDung = KiemTra.TuyChon(lenh.NoiDung, "nội dung", 4000);
        var loai = await KiemTraPhuCapAsync(lenh.PhuCap, ct);

        var hienTai = await MucHienTaiAsync(hd, lenh.NgayHieuLuc, ct);
        lenh = lenh with
        {
            NoiDung = noiDung,
            LuongCoBanMoi = lenh.LuongCoBanMoi == hienTai.LuongCoBan ? null : lenh.LuongCoBanMoi,
            LuongHieuQuaMoi = lenh.LuongHieuQuaMoi == hienTai.LuongHieuQua ? null : lenh.LuongHieuQuaMoi,
            LuongDongBaoHiemMoi = lenh.LuongDongBaoHiemMoi == hienTai.LuongDongBaoHiem ? null : lenh.LuongDongBaoHiemMoi,
            ChucDanhMoiId = lenh.ChucDanhMoiId == hienTai.ChucDanhId ? null : lenh.ChucDanhMoiId,
            PhuCap = [.. lenh.PhuCap.Where(p => KhacHienTai(p, hienTai))],
        };
        if (lenh is { LuongCoBanMoi: null, LuongHieuQuaMoi: null, LuongDongBaoHiemMoi: null, ChucDanhMoiId: null }
            && lenh.PhuCap.Count == 0 && noiDung is null)
            throw new LoiNghiepVuException(MaLoiHopDong.PhuLucKhongCoThayDoi, "Phụ lục không có nội dung thay đổi.");

        var bh = lenh.LuongDongBaoHiemMoi ?? hienTai.LuongDongBaoHiem;
        if (lenh.LuongDongBaoHiemMoi is not null)
        {
            var muc = await toiThieuVung.LayLuongToiThieuVungAsync(lenh.NgayHieuLuc, ct);
            var toiThieu = hd.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? muc?.MucGio : muc?.MucThang;
            if (toiThieu is decimal m && bh < m)
                throw new LoiNghiepVuException(MaLoiHopDong.LuongDongBhDuoiToiThieuVung,
                    $"Lương đóng BH phải tối thiểu {m:N0} (lương tối thiểu vùng tại ngày hiệu lực).");
        }
        var canhBao = new List<string>();
        if (bh > TongCoSoBaoHiem(lenh, hienTai, loai)) canhBao.Add(MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan);
        return (canhBao, lenh);
    }

    /// <summary>
    /// Mức của HĐ trước ngày <paramref name="ngay"/>: HĐ gốc + phụ lục hiệu lực có ngày &lt; ngay; phụ cấp theo
    /// <c>HopDongPhuCap</c> (ngày &lt; ngay; trường hợp ngay = ngày hiệu lực HĐ lấy mức gốc).
    /// </summary>
    public async Task<MucHopDongHienTai> MucHienTaiAsync(HopDong hd, DateOnly ngay, CancellationToken ct)
    {
        var dsPl = await db.PhuLucHopDong.AsNoTracking()
            .Where(p => p.HopDongId == hd.Id && p.TrangThai == TrangThaiHopDong.HieuLuc && p.NgayHieuLuc < ngay)
            .OrderBy(p => p.NgayHieuLuc).ToListAsync(ct);
        decimal cb = hd.LuongCoBan, hq = hd.LuongHieuQua, bh = hd.LuongDongBaoHiem;
        var cd = hd.ChucDanhId;
        foreach (var p in dsPl)
        {
            cb = p.LuongCoBanMoi ?? cb;
            hq = p.LuongHieuQuaMoi ?? hq;
            bh = p.LuongDongBaoHiemMoi ?? bh;
            cd = p.ChucDanhMoiId ?? cd;
        }
        var pc = (await db.HopDongPhuCap.AsNoTracking()
                .Where(p => p.HopDongId == hd.Id && (p.NgayHieuLuc < ngay || p.PhuLucHopDongId == null))
                .ToListAsync(ct))
            .GroupBy(p => p.LoaiPhuCapId)
            .ToDictionary(g => g.Key, g =>
            {
                var x = g.OrderByDescending(p => p.NgayHieuLuc).First();
                return (x.SoTien, x.TyLe);
            });
        return new MucHopDongHienTai(cb, hq, bh, cd, pc);
    }

    private static bool KhacHienTai(PhuCapLenh p, MucHopDongHienTai hienTai) =>
        hienTai.PhuCap.TryGetValue(p.LoaiPhuCapId, out var cu)
            ? (cu.SoTien ?? 0) != (p.SoTien ?? 0) || (cu.TyLe ?? 0) != (p.TyLe ?? 0)
            : (p.SoTien ?? 0) != 0 || (p.TyLe ?? 0) != 0; // chưa có mà nhập 0 ⇒ không đổi

    /// <summary>W6002: lương CB sau thay đổi + phụ cấp khoán tháng tính BH (tỷ lệ quy theo lương CB mới).</summary>
    private static decimal TongCoSoBaoHiem(
        PhuLucLenh lenh, MucHopDongHienTai hienTai, IReadOnlyDictionary<int, LoaiPhuCap> loaiMoi)
    {
        var cb = lenh.LuongCoBanMoi ?? hienTai.LuongCoBan;
        var pc = hienTai.PhuCap.ToDictionary(k => k.Key, k => k.Value);
        foreach (var p in lenh.PhuCap) pc[p.LoaiPhuCapId] = (p.SoTien, p.TyLe);
        return cb + pc.Where(k => loaiMoi.TryGetValue(k.Key, out var l) && l.TinhBaoHiem && l.CachTinh == CachTinhPhuCap.TheoThang)
            .Sum(k => k.Value.SoTien ?? ThongTinHopDongLenh.TheoTyLe(cb, k.Value.TyLe ?? 0));
    }

    /// <summary>
    /// Loại tồn tại, đang hoạt động, không trùng; giá trị đúng đơn vị tính của loại; cho phép 0 (= bỏ phụ cấp).
    /// Trả về mọi loại đang hoạt động để tính W6002.
    /// </summary>
    private async Task<IReadOnlyDictionary<int, LoaiPhuCap>> KiemTraPhuCapAsync(
        IReadOnlyList<PhuCapLenh> phuCap, CancellationToken ct)
    {
        var dsId = phuCap.Select(p => p.LoaiPhuCapId).ToList();
        if (dsId.Count != dsId.Distinct().Count())
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mỗi loại phụ cấp chỉ nhập một lần.");
        var loai = await db.LoaiPhuCap.AsNoTracking().ToDictionaryAsync(l => l.Id, ct);
        foreach (var p in phuCap)
        {
            if (!loai.TryGetValue(p.LoaiPhuCapId, out var l) || !l.DangHoatDong)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Loại phụ cấp không tồn tại hoặc đã ngừng.");
            var hopLe = l.DonViTinh == DonViTinhPhuCap.TyLe
                ? p.SoTien is null && p.TyLe is >= 0
                : p.TyLe is null && p.SoTien is >= 0;
            if (!hopLe)
                throw new LoiNghiepVuException(MaLoiHopDong.PhuCapSaiDonViTinh,
                    $"Phụ cấp {l.Ten} phải nhập đúng đơn vị tính của loại (số tiền hoặc tỷ lệ %).");
        }
        return loai;
    }
}
