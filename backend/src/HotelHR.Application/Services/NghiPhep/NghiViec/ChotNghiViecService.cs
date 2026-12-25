using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.NghiViec;

/// <summary>Chốt phép / nghỉ bù khi áp dụng QĐ thôi việc (module-4/02 §7, 04 §7, FR-PN-05).</summary>
public interface IChotNghiViec
{
    /// <summary>Gọi trong giao dịch áp dụng QĐ (chưa commit); chạy lại cùng QĐ không ghi trùng.</summary>
    Task ChotAsync(int nhanVienId, DateOnly ngayNghi, int quyetDinhId, CancellationToken ct);
}

public sealed class ChotNghiViecService(
    IAppDbContext db, ISoDuNghiService soDu, ICapPhepService capPhep, IThamSoService thamSo, ICurrentUser user,
    ITenNguoiDungService tenNguoiDung, TimeProvider time) : IChotNghiViec
{
    public const string LyDoHuy = "Thôi việc theo QĐ";

    public static string TienTo(int quyetDinhId) => $"NV:{quyetDinhId.ToString(CultureInfo.InvariantCulture)}:";

    public async Task ChotAsync(int nhanVienId, DateOnly ngayNghi, int quyetDinhId, CancellationToken ct)
    {
        var tienTo = TienTo(quyetDinhId);
        await soDu.KhoaNhanVienAsync(nhanVienId, ct);
        if (await db.SoDuNghi.AnyAsync(x => x.NhanVienId == nhanVienId && x.MaNguon != null
                && x.MaNguon.StartsWith(tienTo), ct))
            return;

        var nguoi = user.Id ?? await tenNguoiDung.IdTheoTenDangNhapAsync(
            await db.QuyetDinhNhanSu.Where(q => q.Id == quyetDinhId).Select(q => q.NguoiTao).FirstOrDefaultAsync(ct), ct);
        await XuLyDonAsync(nhanVienId, ngayNghi, nguoi, ct);
        await db.SaveChangesAsync(ct); // bút toán hoàn của bước 1 phải vào CSDL trước khi đọc khả dụng
        await ChotPhepAsync(nhanVienId, ngayNghi, tienTo, ct);
        await db.SaveChangesAsync(ct);
        await ChotNghiBuAsync(nhanVienId, ngayNghi, tienTo, ct);
    }

    /// <summary>Bước 1: đơn / phiếu chờ có ngày &gt; ngày nghỉ ⇒ hủy; đơn đã duyệt ⇒ rút ngắn về ngày nghỉ.</summary>
    private async Task XuLyDonAsync(int nvId, DateOnly ngayNghi, int? nguoi, CancellationToken ct)
    {
        var homNay = time.HomNay();
        var dsDon = await db.DonNghiPhep.Include(d => d.Ngay)
            .Where(d => d.NhanVienId == nvId && d.DenNgay > ngayNghi && (d.TrangThai == TrangThaiDon.ChoDuyet
                || d.TrangThai == TrangThaiDon.ChoGMDuyet || d.TrangThai == TrangThaiDon.DaDuyet))
            .ToListAsync(ct);
        var quyTheoLoai = await db.LoaiNghiPhep.AsNoTracking().ToDictionaryAsync(l => l.Id, l => l.QuyTru, ct);
        foreach (var don in dsDon)
        {
            var truoc = don.TrangThai;
            var quy = don.LoaiNghiPhepId is int lid ? quyTheoLoai.GetValueOrDefault(lid) : null;
            if (truoc != TrangThaiDon.DaDuyet)
            {
                await soDu.HoanTamGiuAsync(don.Id, homNay, ct);
                Huy(don, truoc, nguoi);
                continue;
            }
            if (don.TuNgay > ngayNghi)
            {
                if (quy is LoaiQuyNghi q) await soDu.HoanLaiAsync(don.Id, q, DonNghiAnhXa.LuongTru(don, q), homNay, ct);
                Huy(don, truoc, nguoi);
                continue;
            }
            var cu = quy is LoaiQuyNghi q0 ? DonNghiAnhXa.LuongTru(don, q0) : don.SoNgay;
            var giu = don.Ngay.Where(x => x.Ngay <= ngayNghi).OrderBy(x => x.Ngay).ToList();
            var denCu = don.DenNgay;
            DonNghiAnhXa.GanNgay(db, don, [.. giu.Select(x =>
                new NgayTrongDonDto(x.Ngay, LoaiNgayLich.LamViec, x.Buoi, x.SoNgay, x.SoGio, true))]);
            don.DenNgay = giu.Count > 0 ? giu[^1].Ngay : ngayNghi;
            if (giu.Count > 0) don.BuoiKetThuc = giu[^1].Buoi;
            var moi = quy is LoaiQuyNghi q1 ? DonNghiAnhXa.LuongTru(don, q1) : don.SoNgay;
            if (quy is LoaiQuyNghi q2 && cu > moi) await soDu.HoanLaiAsync(don.Id, q2, cu - moi, homNay, ct);
            Ghi(don, HanhDongDuyet.RutNgan, truoc, nguoi,
                $"{DonNghiAnhXa.KhoangNgan(don.TuNgay, denCu)} → {DonNghiAnhXa.KhoangNgan(don.TuNgay, don.DenNgay)}: {LyDoHuy}");
        }

        // Phiếu OT sau ngày nghỉ còn chờ duyệt / đã duyệt chưa xác nhận ⇒ hủy (không còn làm OT).
        var dsPhieu = await db.PhieuOT
            .Where(p => p.NhanVienId == nvId && p.NgayOT > ngayNghi && !p.DaXacNhanGio
                && (p.TrangThai == TrangThaiDon.ChoDuyet || p.TrangThai == TrangThaiDon.ChoGMDuyet
                    || p.TrangThai == TrangThaiDon.DaDuyet))
            .ToListAsync(ct);
        foreach (var p in dsPhieu) Huy(p, p.TrangThai, nguoi);
    }

    /// <summary>Bước 2–3 (phép năm): điều chỉnh về định mức tỷ lệ rồi thanh toán khả dụng còn lại (gồm tồn còn hạn).</summary>
    private async Task ChotPhepAsync(int nvId, DateOnly ngayNghi, string tienTo, CancellationToken ct)
    {
        var nam = ngayNghi.Year;
        var vaoLam = await db.NhanVien.Where(n => n.Id == nvId).Select(n => n.NgayVaoLam).FirstAsync(ct);
        var tyLe = await thamSo.LaySoThapPhanAsync(MaThamSo.PhepThangDuDieuKienTyLe, ngayNghi, ct);
        var dinhMuc = TyLePhepNghiViec.DinhMucTyLe(await capPhep.DinhMucAsync(nvId, nam, ct),
            TyLePhepNghiViec.SoThangDuDieuKien(vaoLam, ngayNghi, nam, tyLe));
        var daCap = await db.SoDuNghi.Where(x => x.NhanVienId == nvId && x.LoaiQuy == LoaiQuyNghi.PhepNam
                && x.NamPhep == nam && (x.LoaiButToan == LoaiButToanNghi.CapPhep || x.LoaiButToan == LoaiButToanNghi.DieuChinh))
            .SumAsync(x => x.SoLuong, ct);
        var khaDung = new Dictionary<int, decimal>(await soDu.KhaDungPhepAsync(nvId, ct: ct));
        var dc = TyLePhepNghiViec.DieuChinh(dinhMuc, daCap, khaDung.GetValueOrDefault(nam));
        if (dc != 0)
        {
            await soDu.GhiNeuChuaCoAsync(ButToan(nvId, LoaiQuyNghi.PhepNam, LoaiButToanNghi.DieuChinh, dc, nam, ngayNghi,
                $"{tienTo}PHEP:DC", $"Định mức phép tỷ lệ khi nghỉ việc: {dinhMuc:0.##} ngày"), ct);
            khaDung[nam] = khaDung.GetValueOrDefault(nam) + dc;
        }
        var thanhToan = new Dictionary<int, decimal> { [nam] = khaDung.GetValueOrDefault(nam) };
        if (ngayNghi <= await soDu.HanTonAsync(nam - 1, ct)) thanhToan[nam - 1] = khaDung.GetValueOrDefault(nam - 1);
        foreach (var (namPhep, soLuong) in thanhToan.Where(x => x.Value > 0))
            await soDu.GhiNeuChuaCoAsync(ButToan(nvId, LoaiQuyNghi.PhepNam, LoaiButToanNghi.ThanhToanNghiViec, -soLuong,
                namPhep, ngayNghi, $"{tienTo}PHEP:{namPhep.ToString(CultureInfo.InvariantCulture)}",
                $"Thanh toán phép năm {namPhep} khi nghỉ việc"), ct);
    }

    /// <summary>Bước 3 (nghỉ bù): thanh toán còn lại của từng nguồn còn hạn tại ngày nghỉ.</summary>
    private async Task ChotNghiBuAsync(int nvId, DateOnly ngayNghi, string tienTo, CancellationToken ct)
    {
        foreach (var n in (await soDu.NguonNghiBuAsync(nvId, ct: ct)).Where(n => n.HanDung >= ngayNghi))
        {
            var bt = ButToan(nvId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.ThanhToanNghiViec, -n.ConLai, null, ngayNghi,
                $"{tienTo}BU:{n.ButToanId.ToString(CultureInfo.InvariantCulture)}", "Thanh toán giờ nghỉ bù khi nghỉ việc");
            bt.ButToanGocId = n.ButToanId;
            bt.DonTuId = n.DonTuId;
            await soDu.GhiNeuChuaCoAsync(bt, ct);
        }
    }

    private static SoDuNghi ButToan(int nvId, LoaiQuyNghi quy, LoaiButToanNghi loai, decimal soLuong, int? namPhep,
        DateOnly ngay, string maNguon, string ghiChu) => new()
    {
        NhanVienId = nvId, LoaiQuy = quy, LoaiButToan = loai, SoLuong = soLuong, NamPhep = namPhep, NgayHieuLuc = ngay,
        MaNguon = maNguon, GhiChu = ghiChu,
    };

    private void Huy(DonTu don, TrangThaiDon truoc, int? nguoi)
    {
        don.TrangThai = TrangThaiDon.DaHuy;
        Ghi(don, HanhDongDuyet.Huy, truoc, nguoi, LyDoHuy);
    }

    /// <summary>Lịch sử cần tài khoản thực hiện; QĐ áp dụng bởi job mà người lập không còn tài khoản ⇒ bỏ qua vết.</summary>
    private void Ghi(DonTu don, HanhDongDuyet hanhDong, TrangThaiDon truoc, int? nguoi, string ghiChu)
    {
        if (nguoi is int id) DonNghiAnhXa.GhiLichSu(don, hanhDong, truoc, id, time.GetUtcNow().UtcDateTime, ghiChu);
    }
}
