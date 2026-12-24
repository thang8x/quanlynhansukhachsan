using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Kiểm tra BR của nội dung HĐ cần đọc CSDL (R1, R2) rồi gọi <see cref="KiemTraHopDong"/> (R3–R10, W1).
/// Dùng khi tạo / sửa nháp (FR-HD-01…05) và khi trình duyệt (FR-HD-06 – kiểm lại vì tham số / LTTV / HĐ khác có thể đã đổi).
/// </summary>
public sealed class KiemTraHopDongCsdl(IAppDbContext db, IThamSoService thamSo, ILuongToiThieuVungService toiThieuVung)
{
    /// <param name="hopDongId">HĐ đang sửa / trình – loại khỏi kiểm tra chồng thời gian; null khi tạo mới.</param>
    /// <returns>
    /// Mã cảnh báo không chặn và nội dung đã chuẩn hóa: nhóm lao động mặc định theo hồ sơ NV, lương thử việc
    /// = lương chính thức × tỷ lệ (analyze/dieu-chinh-lap-hop-dong P1, P2).
    /// </returns>
    public async Task<(IReadOnlyList<string> CanhBao, ThongTinHopDongLenh Lenh)> KiemTraAsync(
        int nhanVienId, int? hopDongId, ThongTinHopDongLenh lenh, CancellationToken ct)
    {
        var nv = await db.NhanVien.AsNoTracking().Where(n => n.Id == nhanVienId)
            .Select(n => new { n.TrangThai, n.NhomLaoDong }).FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Nhân viên không tồn tại.");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiHopDong.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");

        if (!Enum.IsDefined(lenh.Loai) || !Enum.IsDefined(lenh.HinhThucTraLuong)
            || lenh.NhomLaoDong is { } nhom && !Enum.IsDefined(nhom))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Loại hợp đồng, nhóm lao động hoặc hình thức trả lương không hợp lệ.");
        lenh = lenh.ChuanHoa() with { NhomLaoDong = lenh.NhomLaoDong ?? nv.NhomLaoDong };

        var chucDanh = await db.ChucDanh.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == lenh.ChucDanhId && c.DangHoatDong, ct)
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Chức danh không tồn tại hoặc đã ngừng.");
        if (!await db.BoPhan.AnyAsync(b => b.Id == lenh.BoPhanId && b.DangHoatDong, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Bộ phận không tồn tại hoặc đã ngừng.");
        var loaiPhuCap = await KiemTraPhuCapAsync(lenh.PhuCap, ct);

        var ngayApDung = lenh.NgayHieuLuc; // tham số và mức tối thiểu vùng theo ngày hiệu lực HĐ
        var muc = await toiThieuVung.LayLuongToiThieuVungAsync(ngayApDung, ct);
        var hopDongKhac = await db.HopDong.AsNoTracking()
            .Where(h => h.NhanVienId == nhanVienId && h.Id != hopDongId)
            .Select(h => new HopDongDaCo(h.Id, h.Loai, h.TrangThai, h.NgayHieuLuc, h.NgayHetHan, h.ChucDanhId, h.HopDongTruocId))
            .ToListAsync(ct);
        var boiCanh = new BoiCanhKiemTraHopDong(
            chucDanh.TrinhDoYeuCau,
            await thamSo.LaySoNguyenAsync(MaThamSo.HdTyLeLuongThuViec, ngayApDung, ct),
            await thamSo.LaySoNguyenAsync(MaThamSo.HdXdthThoiHanToiDaThang, ngayApDung, ct),
            await thamSo.LaySoNguyenAsync(MaThamSo.HdXdthSoLanToiDa, ngayApDung, ct),
            muc?.MucThang, muc?.MucGio, hopDongKhac,
            TongPhuCapTinhBaoHiem(lenh, loaiPhuCap));

        var canhBao = KiemTraHopDong.KiemTraTatCa(lenh, boiCanh).ToList();
        if (lenh.NhomLaoDong != nv.NhomLaoDong) // P1: không chặn – HR có thể chủ ý ký khác hồ sơ
            canhBao.Add(MaCanhBaoHopDong.NhomLaoDongKhacHoSo);
        return (canhBao, lenh);
    }

    /// <summary>
    /// W6002: chỉ phụ cấp khoán tháng thuộc loại tính BH; phụ cấp tỷ lệ quy ra tiền theo cơ sở tính
    /// (ngày công / giờ / quý phụ thuộc chấm công – không cộng).
    /// </summary>
    public static decimal TongPhuCapTinhBaoHiem(ThongTinHopDongLenh lenh, IReadOnlyDictionary<int, LoaiPhuCap> loai) =>
        lenh.PhuCap.Select(p => (P: p, L: loai[p.LoaiPhuCapId]))
            .Where(t => t.L.TinhBaoHiem && t.L.CachTinh == CachTinhPhuCap.TheoThang)
            .Sum(t => t.L.DonViTinh == DonViTinhPhuCap.TyLe
                ? ThongTinHopDongLenh.TheoTyLe(CoSo(lenh, t.L.CoSoTinh), t.P.TyLe ?? 0)
                : t.P.SoTien ?? 0);

    private static decimal CoSo(ThongTinHopDongLenh lenh, CoSoTinhPhuCap? coSo) => coSo switch
    {
        CoSoTinhPhuCap.LuongThoaThuan => lenh.LuongCoBan + lenh.LuongHieuQua,
        CoSoTinhPhuCap.LuongDongBaoHiem => lenh.LuongDongBaoHiem,
        _ => lenh.LuongCoBan,
    };

    /// <summary>R2: loại phụ cấp tồn tại, đang hoạt động, không trùng; giá trị đúng đơn vị tính của loại (P3).</summary>
    private async Task<IReadOnlyDictionary<int, LoaiPhuCap>> KiemTraPhuCapAsync(
        IReadOnlyList<PhuCapLenh> phuCap, CancellationToken ct)
    {
        var dsId = phuCap.Select(p => p.LoaiPhuCapId).ToList();
        if (dsId.Count != dsId.Distinct().Count())
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mỗi loại phụ cấp chỉ nhập một lần.");
        var loai = await db.LoaiPhuCap.AsNoTracking().Where(l => dsId.Contains(l.Id) && l.DangHoatDong)
            .ToDictionaryAsync(l => l.Id, ct);
        if (loai.Count != dsId.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Loại phụ cấp không tồn tại hoặc đã ngừng.");
        foreach (var p in phuCap)
        {
            var hopLe = loai[p.LoaiPhuCapId].DonViTinh == DonViTinhPhuCap.TyLe
                ? p.SoTien is null && p.TyLe is > 0      // Q11: không giới hạn trên
                : p.TyLe is null && p.SoTien is >= 0;
            if (!hopLe)
                throw new LoiNghiepVuException(MaLoiHopDong.PhuCapSaiDonViTinh,
                    $"Phụ cấp {loai[p.LoaiPhuCapId].Ten} phải nhập đúng đơn vị tính của loại (số tiền hoặc tỷ lệ % > 0).");
        }
        return loai;
    }
}
