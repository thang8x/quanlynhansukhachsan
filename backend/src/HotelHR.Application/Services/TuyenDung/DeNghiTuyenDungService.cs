using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;
using D = HotelHR.Domain.Enums.TrangThaiDeNghi;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Đề nghị tuyển dụng (FR-TD-08…10; module-2/02 §8.3).</summary>
public interface IDeNghiTuyenDungService
{
    /// <summary>Hồ sơ đang phỏng vấn (hoặc đề nghị lại sau khi lần trước hủy); tối đa một đề nghị đang mở.</summary>
    Task<DeNghiTuyenDungDto> TaoAsync(TaoDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    Task<DeNghiTuyenDungDto> CapNhatAsync(CapNhatDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    /// <summary>Không cần duyệt ⇒ đã gửi ứng viên; cần duyệt (BR-23) ⇒ chờ GM duyệt.</summary>
    Task<DeNghiTuyenDungDto> GuiAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    Task<DeNghiTuyenDungDto> DuyetAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    Task<DeNghiTuyenDungDto> TraLaiAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    Task<DeNghiTuyenDungDto> HuyAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default);
    Task<DeNghiTuyenDungDto> GhiNhanPhanHoiAsync(GhiNhanPhanHoiDeNghiLenh lenh, CancellationToken ct = default);
    Task<IReadOnlyList<DeNghiTuyenDungDto>> TheoHoSoAsync(int hoSoId, CancellationToken ct = default);
    /// <summary>Đề nghị chờ GM duyệt (hàng chờ "cần tôi xử lý").</summary>
    Task<IReadOnlyList<DeNghiTuyenDungDto>> ChoDuyetAsync(CancellationToken ct = default);
    IReadOnlyList<A> HanhDongDuocPhep(DeNghiTuyenDungDto d);
}

public sealed class DeNghiTuyenDungService(
    IAppDbContext db, ICurrentUser user, TimeProvider time, KiemTraDeNghiTuyenDung kiemTra, LichSuTuyenDung lichSu)
    : IDeNghiTuyenDungService
{
    private static readonly MayTrangThai<D, A> May = MayTrangThaiDeNghi.May;

    public async Task<DeNghiTuyenDungDto> TaoAsync(TaoDeNghiTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var h = await db.HoSoTuyenDung.FirstOrDefaultAsync(x => x.Id == lenh.HoSoTuyenDungId, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        if (h.DaAnDanh) throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã ẩn danh.");
        var truoc = h.TrangThai;
        var moi = MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(truoc, A.TaoDeNghi);
        if (await db.DeNghiTuyenDung.AnyAsync(d => d.HoSoTuyenDungId == h.Id
                && (d.TrangThai == D.Nhap || d.TrangThai == D.ChoDuyet || d.TrangThai == D.DaGui), ct))
            throw new LoiNghiepVuException(MaLoiTuyenDung.DaCoDeNghiDangMo, "Hồ sơ đã có đề nghị đang xử lý.");

        var lan = await db.DeNghiTuyenDung.IgnoreQueryFilters().Where(d => d.HoSoTuyenDungId == h.Id)
            .MaxAsync(d => (int?)d.LanDeNghi, ct) ?? 0;
        var dn = new DeNghiTuyenDung { HoSoTuyenDungId = h.Id, LanDeNghi = lan + 1, TrangThai = D.Nhap };
        await kiemTra.GanAsync(dn, lenh.ThongTin, ct);
        db.DeNghiTuyenDung.Add(dn);
        lichSu.DeNghi(dn, A.Tao, null, null);
        if (moi != truoc)
        {
            h.TrangThai = moi;
            lichSu.HoSo(h, A.TaoDeNghi, truoc, $"Đề nghị lần {dn.LanDeNghi}");
        }
        await LuuAsync(ct);
        return DeNghiTuyenDungDto.Tu(dn);
    }

    public async Task<DeNghiTuyenDungDto> CapNhatAsync(CapNhatDeNghiTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var dn = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        May.Chuyen(dn.TrangThai, A.CapNhat);
        await kiemTra.GanAsync(dn, lenh.ThongTin, ct);
        await LuuAsync(ct);
        return DeNghiTuyenDungDto.Tu(dn);
    }

    public async Task<DeNghiTuyenDungDto> GuiAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var dn = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        await kiemTra.TinhCanDuyetAsync(dn, ct); // khung lương / phiếu có thể đã đổi sau khi lập
        return await ChuyenAsync(dn, dn.CanDuyet ? A.GuiDuyet : A.Gui, lenh.YKien, ct);
    }

    public async Task<DeNghiTuyenDungDto> DuyetAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var dn = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        May.Chuyen(dn.TrangThai, A.Duyet);
        dn.NguoiDuyetId = user.Id;
        dn.NgayDuyet = time.GetUtcNow().UtcDateTime;
        return await ChuyenAsync(dn, A.Duyet, lenh.YKien, ct);
    }

    public async Task<DeNghiTuyenDungDto> TraLaiAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default) =>
        await ChuyenAsync(await TimAsync(lenh.Id, lenh.RowVersion, ct), A.TraLai, LichSuTuyenDung.BatBuocYKien(lenh.YKien), ct);

    public async Task<DeNghiTuyenDungDto> HuyAsync(XuLyDeNghiTuyenDungLenh lenh, CancellationToken ct = default) =>
        await ChuyenAsync(await TimAsync(lenh.Id, lenh.RowVersion, ct), A.Huy, lenh.YKien, ct);

    public async Task<DeNghiTuyenDungDto> GhiNhanPhanHoiAsync(GhiNhanPhanHoiDeNghiLenh lenh, CancellationToken ct = default)
    {
        var dn = await TimAsync(lenh.Id, lenh.RowVersion, ct);
        if (dn.TrangThai == D.ChoDuyet)
            throw new LoiNghiepVuException(MaLoiTuyenDung.LuongDeNghiCanDuyet, "Đề nghị cần GM duyệt trước khi gửi.");
        var hanhDong = lenh.DongY ? A.GhiNhanPhanHoi : A.TuChoi;
        var moi = May.Chuyen(dn.TrangThai, hanhDong);
        var h = await db.HoSoTuyenDung.FirstAsync(x => x.Id == dn.HoSoTuyenDungId, ct);
        var truocHoSo = h.TrangThai;
        var moiHoSo = MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(truocHoSo, hanhDong);
        var ghiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", LichSuTuyenDung.DoDaiYKien);

        var truoc = dn.TrangThai;
        dn.TrangThai = moi;
        dn.NgayPhanHoi = time.GetUtcNow().UtcDateTime;
        lichSu.DeNghi(dn, hanhDong, truoc, ghiChu);
        if (!lenh.DongY)
        {
            h.LyDoKhongTuyenId = await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.LyDoKhongTuyen
                && d.Ma == MaDanhMucHeThong.TuChoiDeNghi).Select(d => d.Id).FirstAsync(ct);
            h.GhiChuKetQua = ghiChu;
            h.NgayKetThuc = time.HomNay();
        }
        h.TrangThai = moiHoSo;
        lichSu.HoSo(h, hanhDong, truocHoSo, ghiChu);
        await LuuAsync(ct);
        return DeNghiTuyenDungDto.Tu(dn);
    }

    public async Task<IReadOnlyList<DeNghiTuyenDungDto>> TheoHoSoAsync(int hoSoId, CancellationToken ct = default) =>
        [.. (await db.DeNghiTuyenDung.AsNoTracking().Where(d => d.HoSoTuyenDungId == hoSoId).OrderBy(d => d.LanDeNghi)
            .ToListAsync(ct)).Select(DeNghiTuyenDungDto.Tu)];

    public async Task<IReadOnlyList<DeNghiTuyenDungDto>> ChoDuyetAsync(CancellationToken ct = default) =>
        [.. (await db.DeNghiTuyenDung.AsNoTracking().Where(d => d.TrangThai == D.ChoDuyet).OrderBy(d => d.NgayTao)
            .ToListAsync(ct)).Select(DeNghiTuyenDungDto.Tu)];

    public IReadOnlyList<A> HanhDongDuocPhep(DeNghiTuyenDungDto d)
    {
        var quanLy = user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy);
        var duyet = user.CoQuyen(DanhSachQuyen.TuyenDungDuyet);
        return [.. May.HanhDongHopLe(d.TrangThai).Where(h => h switch
        {
            A.Duyet or A.TraLai => duyet,
            A.GuiDuyet => false, // cùng nút "Gửi"
            _ => quanLy,
        })];
    }

    private async Task<DeNghiTuyenDungDto> ChuyenAsync(DeNghiTuyenDung dn, A hanhDong, string? yKien, CancellationToken ct)
    {
        var truoc = dn.TrangThai;
        dn.TrangThai = May.Chuyen(truoc, hanhDong);
        lichSu.DeNghi(dn, hanhDong, truoc, yKien);
        await LuuAsync(ct);
        return DeNghiTuyenDungDto.Tu(dn);
    }

    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            // UX_DeNghiTuyenDung_MotDeNghiDangMo – hai người cùng lập đề nghị.
            throw new LoiNghiepVuException(MaLoiTuyenDung.DaCoDeNghiDangMo, "Hồ sơ đã có đề nghị đang xử lý.");
        }
    }

    private async Task<DeNghiTuyenDung> TimAsync(int id, string rowVersion, CancellationToken ct)
    {
        var dn = await db.DeNghiTuyenDung.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.DeNghiKhongTonTai, "Đề nghị tuyển dụng không tồn tại.");
        db.KiemTra(dn, rowVersion);
        return dn;
    }
}
