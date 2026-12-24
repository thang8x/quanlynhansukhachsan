using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>
/// Quản lý mẫu văn bản .docx (FR-MAU-01…07, BR-40 – analyze/mau-van-ban API-MAU-201…216). Phiên bản cũ bất biến;
/// tối đa một mẫu mặc định / (loại văn bản, loại HĐ); xóa mềm khi chưa từng in.
/// </summary>
public interface IMauVanBanService
{
    /// <summary>HOP_DONG.QUAN_LY (chọn mẫu khi in) hoặc MAU_VAN_BAN.QUAN_LY. Lọc loại HĐ trả cả mẫu áp mọi loại.</summary>
    Task<IReadOnlyList<MauVanBanDto>> DanhSachAsync(
        LoaiVanBan? loaiVanBan, LoaiHopDong? loaiHopDong, bool? dangHoatDong, CancellationToken ct = default);
    Task<ChiTietMauVanBanDto> ChiTietAsync(int id, CancellationToken ct = default);
    Task<KetQuaLuuMauVanBanDto> TaiLenAsync(ThongTinMauVanBanLenh lenh, TepTaiLen tep, CancellationToken ct = default);
    Task<KetQuaLuuMauVanBanDto> TaiLenPhienBanAsync(
        int id, string rowVersion, TepTaiLen tep, string? ghiChuThayDoi, CancellationToken ct = default);
    Task<MauVanBanDto> CapNhatAsync(
        int id, string rowVersion, string ten, LoaiHopDong? loaiHopDong, string? ghiChu, CancellationToken ct = default);
    Task<MauVanBanDto> DatMacDinhAsync(int id, string rowVersion, CancellationToken ct = default);
    Task<MauVanBanDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default);
    Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class MauVanBanService(IAppDbContext db, ICurrentUser user, PhanTichMauVanBan phanTich, ILuuTruTep luuTru)
    : IMauVanBanService
{
    public const string MaLoaiTep = "mau-van-ban";

    public async Task<IReadOnlyList<MauVanBanDto>> DanhSachAsync(
        LoaiVanBan? loaiVanBan, LoaiHopDong? loaiHopDong, bool? dangHoatDong, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.HopDongQuanLy) && !user.CoQuyen(DanhSachQuyen.MauVanBanQuanLy))
            throw new LoiNghiepVuException(MaLoiHopDong.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        var q = db.MauVanBan.AsNoTracking();
        if (loaiVanBan is { } lvb) q = q.Where(x => x.LoaiVanBan == lvb);
        if (loaiHopDong is { } lhd) q = q.Where(x => x.LoaiHopDong == null || x.LoaiHopDong == lhd);
        if (dangHoatDong is { } hd) q = q.Where(x => x.DangHoatDong == hd);
        return await Chieu(q.OrderBy(x => x.LoaiVanBan).ThenBy(x => x.LoaiHopDong).ThenByDescending(x => x.LaMacDinh)
            .ThenBy(x => x.Ten)).ToListAsync(ct);
    }

    public async Task<ChiTietMauVanBanDto> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var mau = await Chieu(db.MauVanBan.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw LoiKhongTimThay();
        var ds = await db.MauVanBanPhienBan.AsNoTracking().Where(p => p.MauVanBanId == id)
            .OrderByDescending(p => p.PhienBan).ToListAsync(ct);
        return new ChiTietMauVanBanDto(mau, [.. ds.Select(p =>
        {
            var t = DanhSachTruongMau.Doc(p.DanhSachTruong);
            return new MauVanBanPhienBanDto(p.Id, p.PhienBan, p.TenFile, p.KichThuoc, p.NgayTao, p.NguoiTao,
                t.HopLe, t.KhongNhanDien, p.GhiChuThayDoi, DuongDanTep.Tep(MaLoaiTep, p.Id));
        })]);
    }

    public async Task<KetQuaLuuMauVanBanDto> TaiLenAsync(
        ThongTinMauVanBanLenh lenh, TepTaiLen tep, CancellationToken ct = default)
    {
        var ten = KiemTra.BatBuoc(lenh.Ten, "tên mẫu", 200);
        var loaiHd = lenh.LoaiVanBan == LoaiVanBan.HopDong ? lenh.LoaiHopDong : null;
        var (pb, truong) = await phanTich.TaoPhienBanAsync(lenh.LoaiVanBan, 1, tep, null, ct);
        var mau = new MauVanBan
        {
            Ten = ten, LoaiVanBan = lenh.LoaiVanBan, LoaiHopDong = loaiHd, PhienBanHienTai = 1,
            GhiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", 1000),
        };
        mau.PhienBan.Add(pb);
        await LuuHoacXoaTepAsync(pb.DuongDan, () => db.TrongTransactionAsync(async c =>
        {
            db.MauVanBan.Add(mau);
            await db.SaveChangesAsync(c);
            if (lenh.LaMacDinh) await DatMacDinhTrongNhomAsync(mau, c);
            return 0;
        }, ct));
        return await KetQuaAsync(mau.Id, 1, truong, ct);
    }

    public async Task<KetQuaLuuMauVanBanDto> TaiLenPhienBanAsync(
        int id, string rowVersion, TepTaiLen tep, string? ghiChuThayDoi, CancellationToken ct = default)
    {
        var mau = await TimAsync(id, ct);
        db.KiemTra(mau, rowVersion);
        var so = mau.PhienBanHienTai + 1;
        var (pb, truong) = await phanTich.TaoPhienBanAsync(mau.LoaiVanBan, so, tep, ghiChuThayDoi, ct);
        pb.MauVanBanId = mau.Id;
        mau.PhienBanHienTai = so;
        db.MauVanBanPhienBan.Add(pb);
        await LuuHoacXoaTepAsync(pb.DuongDan, async () =>
        {
            await db.LuuCoKiemTraAsync(ct);
            return 0;
        });
        return await KetQuaAsync(mau.Id, so, truong, ct);
    }

    public async Task<MauVanBanDto> CapNhatAsync(
        int id, string rowVersion, string ten, LoaiHopDong? loaiHopDong, string? ghiChu, CancellationToken ct = default)
    {
        var mau = await TimAsync(id, ct);
        db.KiemTra(mau, rowVersion);
        mau.Ten = KiemTra.BatBuoc(ten, "tên mẫu", 200);
        mau.GhiChu = KiemTra.TuyChon(ghiChu, "ghi chú", 1000);
        var loaiMoi = mau.LoaiVanBan == LoaiVanBan.HopDong ? loaiHopDong : null;
        if (loaiMoi != mau.LoaiHopDong)
        {
            mau.LoaiHopDong = loaiMoi;
            // Q-MAU-06: đổi nhóm mà nhóm mới đã có mặc định ⇒ mẫu này thôi là mặc định.
            if (mau.LaMacDinh && await db.MauVanBan.AnyAsync(x => x.Id != id && x.LaMacDinh
                    && x.LoaiVanBan == mau.LoaiVanBan && x.LoaiHopDong == loaiMoi, ct))
                mau.LaMacDinh = false;
        }
        await db.LuuCoKiemTraAsync(ct);
        return await MotAsync(id, ct);
    }

    public async Task<MauVanBanDto> DatMacDinhAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        await db.TrongTransactionAsync(async c =>
        {
            var mau = await TimAsync(id, c);
            db.KiemTra(mau, rowVersion);
            if (mau.LaMacDinh) return 0;
            if (!mau.DangHoatDong)
                throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai, "Mẫu đã ngừng sử dụng.");
            await DatMacDinhTrongNhomAsync(mau, c);
            return 0;
        }, ct);
        return await MotAsync(id, ct);
    }

    public async Task<MauVanBanDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default)
    {
        var mau = await TimAsync(id, ct);
        db.KiemTra(mau, rowVersion);
        mau.DangHoatDong = dangHoatDong;
        if (!dangHoatDong) mau.LaMacDinh = false; // trang in báo W6004 khi nhóm không còn mẫu
        await db.LuuCoKiemTraAsync(ct);
        return await MotAsync(id, ct);
    }

    public async Task<int> XoaAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var mau = await TimAsync(id, ct);
        db.KiemTra(mau, rowVersion);
        if (await db.LichSuInVanBan.AnyAsync(l => l.MauVanBanPhienBan.MauVanBanId == id, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.MauDaDuocSuDung, "Mẫu đã được dùng để in – chỉ ngừng sử dụng được.");
        var dsPhienBan = await db.MauVanBanPhienBan.Where(p => p.MauVanBanId == id).ToListAsync(ct);
        db.MauVanBanPhienBan.RemoveRange(dsPhienBan);
        mau.LaMacDinh = false;
        db.MauVanBan.Remove(mau);
        await db.LuuCoKiemTraAsync(ct);
        return id;
    }

    /// <summary>Unique lọc theo cờ mặc định ⇒ bỏ cờ mẫu cũ cùng nhóm (lưu) rồi mới đặt mẫu này.</summary>
    private async Task DatMacDinhTrongNhomAsync(MauVanBan mau, CancellationToken ct)
    {
        var cu = await db.MauVanBan.Where(x => x.Id != mau.Id && x.LaMacDinh && x.LoaiVanBan == mau.LoaiVanBan
            && x.LoaiHopDong == mau.LoaiHopDong).ToListAsync(ct);
        foreach (var x in cu) x.LaMacDinh = false;
        await db.SaveChangesAsync(ct);
        mau.LaMacDinh = true;
        await db.LuuCoKiemTraAsync(ct);
    }

    private async Task LuuHoacXoaTepAsync(string duongDan, Func<Task<int>> luu)
    {
        try
        {
            await luu();
        }
        catch
        {
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw;
        }
    }

    private async Task<KetQuaLuuMauVanBanDto> KetQuaAsync(int id, int phienBan, DanhSachTruongMau truong, CancellationToken ct) =>
        new(await MotAsync(id, ct), phienBan, truong.KhongNhanDien,
            truong.KhongNhanDien.Count > 0 ? [MaCanhBaoHopDong.TruongKhongNhanDien] : []);

    private async Task<MauVanBanDto> MotAsync(int id, CancellationToken ct) =>
        await Chieu(db.MauVanBan.AsNoTracking().Where(x => x.Id == id)).FirstAsync(ct);

    private IQueryable<MauVanBanDto> Chieu(IQueryable<MauVanBan> q) => q.Select(x => new
    {
        X = x,
        SoLan = db.LichSuInVanBan.Count(l => l.MauVanBanPhienBan.MauVanBanId == x.Id),
    }).Select(t => new MauVanBanDto(t.X.Id, t.X.Ten, t.X.LoaiVanBan, t.X.LoaiHopDong, t.X.LaMacDinh, t.X.DangHoatDong,
        t.X.PhienBanHienTai, t.X.GhiChu, t.SoLan, t.X.NgayTao, Convert.ToBase64String(t.X.RowVersion)));

    private async Task<MauVanBan> TimAsync(int id, CancellationToken ct) =>
        await db.MauVanBan.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw LoiKhongTimThay();

    private static LoiNghiepVuException LoiKhongTimThay() => new(MaLoiHopDong.KhongTimThay, "Mẫu văn bản không tồn tại.");
}
