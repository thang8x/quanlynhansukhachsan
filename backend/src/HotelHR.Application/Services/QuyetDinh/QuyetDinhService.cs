using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>Lập / sửa / ký / hủy QĐ và tiện ích điều chuyển, cho nghỉ việc (FR-QD-02, 03, 05, 06; 02 §7).</summary>
public interface IQuyetDinhService
{
    Task<QuyetDinhDto> TaoAsync(TaoQuyetDinhLenh lenh, CancellationToken ct = default);
    Task<QuyetDinhDto> CapNhatAsync(CapNhatQuyetDinhLenh lenh, CancellationToken ct = default);
    Task<QuyetDinhDto> KyAsync(KyQuyetDinhLenh lenh, CancellationToken ct = default);
    Task<QuyetDinhDto> HuyAsync(HuyQuyetDinhLenh lenh, CancellationToken ct = default);
    Task<QuyetDinhDto> DieuChuyenAsync(DieuChuyenNhanVienLenh lenh, CancellationToken ct = default);
    Task<QuyetDinhDto> ChoNghiViecAsync(ChoNghiViecLenh lenh, CancellationToken ct = default);

    Task<QuyetDinhDto> TaiLenBanScanAsync(
        int id, string tenFile, long kichThuoc, Stream noiDung, CancellationToken ct = default);
}

public sealed class QuyetDinhService(
    IAppDbContext db, KiemTraQuyetDinh kiemTra, IKiemTraTepService kiemTraTep, ILuuTruTep luuTru) : IQuyetDinhService
{
    private static readonly MayTrangThai<TrangThaiQuyetDinh, HanhDongQuyetDinh> May = MayTrangThaiQuyetDinh.May;

    public async Task<QuyetDinhDto> TaoAsync(TaoQuyetDinhLenh lenh, CancellationToken ct = default)
    {
        var nv = await db.NhanVien.AsNoTracking().FirstOrDefaultAsync(x => x.Id == lenh.NhanVienId, ct)
            ?? throw new LoiNghiepVuException("NHAN_VIEN_KHONG_TON_TAI", "Nhân viên không tồn tại.");
        var qd = new QuyetDinhNhanSu { Loai = lenh.Loai, NhanVienId = nv.Id, TrangThai = TrangThaiQuyetDinh.Nhap };
        await kiemTra.GanAsync(qd, nv, lenh.ThongTin, ct);
        db.QuyetDinhNhanSu.Add(qd);
        await LuuAsync(ct);
        return QuyetDinhDto.Tu(qd);
    }

    public async Task<QuyetDinhDto> CapNhatAsync(CapNhatQuyetDinhLenh lenh, CancellationToken ct = default)
    {
        var qd = await TimAsync(lenh.Id, ct);
        db.KiemTra(qd, lenh.RowVersion);
        May.Chuyen(qd.TrangThai, HanhDongQuyetDinh.CapNhat);
        var nv = await db.NhanVien.AsNoTracking().FirstAsync(x => x.Id == qd.NhanVienId, ct);
        await kiemTra.GanAsync(qd, nv, lenh.ThongTin, ct);
        await LuuAsync(ct);
        return QuyetDinhDto.Tu(qd);
    }

    public async Task<QuyetDinhDto> KyAsync(KyQuyetDinhLenh lenh, CancellationToken ct = default)
    {
        var qd = await TimAsync(lenh.Id, ct);
        db.KiemTra(qd, lenh.RowVersion);
        var moi = May.Chuyen(qd.TrangThai, HanhDongQuyetDinh.Ky);
        kiemTra.KiemTraNgayKy(lenh.NgayKy);

        qd.SoQuyetDinh = await kiemTra.SoQuyetDinhAsync(lenh.SoQuyetDinh, qd.Id, batBuoc: true, ct);
        qd.NgayKy = lenh.NgayKy;
        qd.NguoiKy = KiemTra.BatBuoc(lenh.NguoiKy, "người ký", KiemTraQuyetDinh.DoDaiNguoiKy);
        qd.ChucVuNguoiKy = KiemTra.BatBuoc(lenh.ChucVuNguoiKy, "chức vụ người ký", KiemTraQuyetDinh.DoDaiNguoiKy);
        qd.TrangThai = moi;
        await LuuAsync(ct);
        return QuyetDinhDto.Tu(qd);
    }

    public async Task<QuyetDinhDto> HuyAsync(HuyQuyetDinhLenh lenh, CancellationToken ct = default)
    {
        var qd = await TimAsync(lenh.Id, ct);
        db.KiemTra(qd, lenh.RowVersion);
        var moi = May.Chuyen(qd.TrangThai, HanhDongQuyetDinh.Huy);
        if (string.IsNullOrWhiteSpace(lenh.LyDo))
            throw new LoiNghiepVuException("THIEU_Y_KIEN", "Vui lòng nhập lý do hủy.");
        qd.LyDoHuy = KiemTra.BatBuoc(lenh.LyDo, "lý do hủy", KiemTraQuyetDinh.DoDaiLyDo);
        qd.TrangThai = moi;
        await LuuAsync(ct);
        return QuyetDinhDto.Tu(qd);
    }

    public Task<QuyetDinhDto> DieuChuyenAsync(DieuChuyenNhanVienLenh l, CancellationToken ct = default) =>
        TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.DieuChuyen, l.NhanVienId, new ThongTinQuyetDinhLenh(
            l.NgayHieuLuc, null, l.SoQuyetDinh, l.NoiDung, l.BoPhanMoiId, l.ChucDanhMoiId, l.CapBacMoiId,
            l.NhomLaoDongMoi, null, null, false, null, null)), ct);

    public Task<QuyetDinhDto> ChoNghiViecAsync(ChoNghiViecLenh l, CancellationToken ct = default) =>
        TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.ThoiViec, l.NhanVienId, new ThongTinQuyetDinhLenh(
            l.NgayNghiViec, null, l.SoQuyetDinh, l.GhiChu, null, null, null, null, null, null, false,
            l.LyDoNghiViecId, null)), ct);

    public async Task<QuyetDinhDto> TaiLenBanScanAsync(
        int id, string tenFile, long kichThuoc, Stream noiDung, CancellationToken ct = default)
    {
        var qd = await TimAsync(id, ct);
        if (qd.TrangThai == TrangThaiQuyetDinh.DaHuy)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Quyết định đã hủy – không đính kèm bản scan.");
        await kiemTraTep.KiemTraAsync(tenFile, kichThuoc, ct: ct);
        var tenGoc = Path.GetFileName(tenFile);
        if (tenGoc.Length > 255) tenGoc = tenGoc[^255..];

        var duongDanCu = qd.DuongDanBanScan;
        var duongDanMoi = await luuTru.LuuAsync(NguonTepQuyetDinh.MaLoai, tenGoc, noiDung, ct);
        try
        {
            qd.DuongDanBanScan = duongDanMoi;
            qd.TenFileBanScan = tenGoc;
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await luuTru.XoaAsync(duongDanMoi, CancellationToken.None);
            throw;
        }
        if (duongDanCu is not null) await luuTru.XoaAsync(duongDanCu, CancellationToken.None);
        return QuyetDinhDto.Tu(qd);
    }

    private async Task<QuyetDinhNhanSu> TimAsync(int id, CancellationToken ct) =>
        await db.QuyetDinhNhanSu.FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiQuyetDinh.KhongTonTai, "Quyết định không tồn tại.");

    /// <summary>Lưu; trùng unique index số QĐ (hai người ghi cùng lúc) ⇒ <c>SO_QUYET_DINH_DA_TON_TAI</c>.</summary>
    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw KiemTraQuyetDinh.LoiTrungSo();
        }
    }
}
