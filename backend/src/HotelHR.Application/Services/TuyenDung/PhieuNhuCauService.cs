using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Vòng đời phiếu nhu cầu tuyển dụng (FR-TD-01…04; module-2/02 §8.1).</summary>
public interface IPhieuNhuCauService
{
    Task<PhieuNhuCauDto> TaoAsync(ThongTinPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> CapNhatAsync(CapNhatPhieuNhuCauLenh lenh, CancellationToken ct = default);
    /// <summary>TBP lập ⇒ chờ thẩm định; người có quyền thẩm định lập ⇒ thẳng chờ duyệt.</summary>
    Task<PhieuNhuCauDto> GuiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> ThamDinhAsync(ThamDinhPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> DuyetAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> TuChoiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> TraLaiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> TamDungAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    Task<PhieuNhuCauDto> MoLaiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    /// <summary>Đóng sớm – hồ sơ còn mở không tự loại (HR xử lý; FE cảnh báo theo <c>tienDo.soHoSoDangMo</c>).</summary>
    Task<PhieuNhuCauDto> DongAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
    /// <summary>Đang tuyển chỉ hủy được khi chưa ai được tiếp nhận (FR-TD-04).</summary>
    Task<PhieuNhuCauDto> HuyAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default);
}

public sealed class PhieuNhuCauService(
    IAppDbContext db, ICurrentUser user, TimeProvider time, KiemTraPhieuNhuCau kiemTra, IMaTuSinhService maTuSinh,
    IQuyTrinhDuyetTuyenDung quyTrinh, LichSuTuyenDung lichSu) : IPhieuNhuCauService
{
    private static readonly MayTrangThai<P, A> May = MayTrangThaiPhieuNhuCau.May;

    public async Task<PhieuNhuCauDto> TaoAsync(ThongTinPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var p = new PhieuNhuCauTuyenDung
        {
            SoPhieu = string.Empty, MoTaCongViec = string.Empty, NgayLap = homNay,
            NguoiDeXuatId = user.Id ?? throw new LoiNghiepVuException(MaLoiTuyenDung.KhongDuQuyen, "Bạn chưa đăng nhập."),
            TrangThai = P.Nhap,
        };
        await kiemTra.GanAsync(p, lenh, ct);
        db.PhieuNhuCauTuyenDung.Add(p);
        lichSu.Phieu(p, A.Tao, null, null);

        var tienTo = DinhDangMa.TienToPhieuNhuCau(homNay.Year);
        await maTuSinh.LuuVoiMaTuSinhAsync(async c => p.SoPhieu = await maTuSinh.SinhMaTiepTheoAsync(
            db.PhieuNhuCauTuyenDung.IgnoreQueryFilters().Select(x => x.SoPhieu), tienTo, DinhDangMa.SoChuSoPhieuNhuCau, c), ct);
        return PhieuNhuCauDto.Tu(p);
    }

    public async Task<PhieuNhuCauDto> CapNhatAsync(CapNhatPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        await DamBaoDuocAsync(p, A.CapNhat, ct);
        await kiemTra.GanAsync(p, lenh.ThongTin, ct);
        await db.LuuCoKiemTraAsync(ct);
        return PhieuNhuCauDto.Tu(p);
    }

    public async Task<PhieuNhuCauDto> GuiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        return await ChuyenAsync(p, quyTrinh.HanhDongGui(p.LyDo), lenh.YKien, ct);
    }

    public async Task<PhieuNhuCauDto> ThamDinhAsync(ThamDinhPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        DamBaoTrangThai(p, P.ChoThamDinh);
        return lenh.KetQua switch
        {
            KetQuaThamDinh.Dat => await ChuyenAsync(p, A.ThamDinhDat, lenh.YKien, ct),
            KetQuaThamDinh.TraLai => await ChuyenAsync(p, A.TraLai, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct),
            _ => await ChuyenAsync(p, A.TuChoi, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct),
        };
    }

    public async Task<PhieuNhuCauDto> DuyetAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        DamBaoTrangThai(p, P.ChoDuyet);
        p.NguoiDuyetId = user.Id;
        p.NgayDuyet = time.GetUtcNow().UtcDateTime;
        return await ChuyenAsync(p, A.Duyet, lenh.YKien, ct);
    }

    public async Task<PhieuNhuCauDto> TuChoiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        DamBaoTrangThai(p, P.ChoDuyet);
        return await ChuyenAsync(p, A.TuChoi, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct);
    }

    public async Task<PhieuNhuCauDto> TraLaiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        DamBaoTrangThai(p, P.ChoDuyet);
        return await ChuyenAsync(p, A.TraLai, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct);
    }

    public async Task<PhieuNhuCauDto> TamDungAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default) =>
        await ChuyenAsync(await TimAsync(lenh.Id, lenh.RowVersion, ct), A.TamDung, lenh.YKien, ct);

    public async Task<PhieuNhuCauDto> MoLaiAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default) =>
        await ChuyenAsync(await TimAsync(lenh.Id, lenh.RowVersion, ct), A.MoLai, lenh.YKien, ct);

    public async Task<PhieuNhuCauDto> DongAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default) =>
        await ChuyenAsync(await TimAsync(lenh.Id, lenh.RowVersion, ct), A.Dong, lenh.YKien, ct);

    public async Task<PhieuNhuCauDto> HuyAsync(XuLyPhieuNhuCauLenh lenh, CancellationToken ct = default)
    {
        var p = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        if (p.SoDaTiepNhan > 0)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Phiếu đã có ứng viên được tiếp nhận – không thể hủy, hãy đóng phiếu.");
        return await ChuyenAsync(p, A.Huy, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct);
    }

    private async Task<PhieuNhuCauDto> ChuyenAsync(PhieuNhuCauTuyenDung p, A hanhDong, string? yKien, CancellationToken ct)
    {
        var truoc = p.TrangThai;
        var moi = May.Chuyen(truoc, hanhDong);
        await DamBaoDuocAsync(p, hanhDong, ct);
        p.TrangThai = moi;
        lichSu.Phieu(p, hanhDong, truoc, yKien);
        await db.LuuCoKiemTraAsync(ct);
        return PhieuNhuCauDto.Tu(p);
    }

    /// <summary>Máy trạng thái cho phép nhưng vai trò / phạm vi không ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    private async Task DamBaoDuocAsync(PhieuNhuCauTuyenDung p, A hanhDong, CancellationToken ct)
    {
        May.Chuyen(p.TrangThai, hanhDong);
        var trongPhamVi = await kiemTra.TrongPhamViDeXuatAsync(p.BoPhanId, ct);
        if (!quyTrinh.DuocThucHien(p.TrangThai, hanhDong, trongPhamVi, p.SoDaTiepNhan))
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    /// <summary>Thẩm định (HR) chỉ áp cho phiếu chờ thẩm định; duyệt / từ chối / trả lại (GM) chỉ cho phiếu chờ duyệt.</summary>
    private static void DamBaoTrangThai(PhieuNhuCauTuyenDung p, P trangThai)
    {
        if (p.TrangThai != trangThai)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Thao tác không thực hiện được ở trạng thái hiện tại.");
    }

    private async Task<PhieuNhuCauTuyenDung> TimAsync(int id, string rowVersion, CancellationToken ct)
    {
        var p = await db.PhieuNhuCauTuyenDung.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.PhieuKhongTonTai, "Phiếu nhu cầu không tồn tại.");
        db.KiemTra(p, rowVersion);
        return p;
    }
}
