using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Người ký đại diện bên sử dụng lao động (FR-KY-01…02, BR-41, D8). Đúng một người mặc định:
/// người hoạt động đầu tiên tự thành mặc định; không ngừng được người đang mặc định (quyết định 2026-12-21).
/// </summary>
public interface INguoiKyDaiDienService
{
    /// <param name="conHieuLucNgay">Có giá trị ⇒ chỉ người đang hoạt động và còn hiệu lực tại ngày đó.</param>
    Task<IReadOnlyList<NguoiKyDaiDienDto>> DanhSachAsync(DateOnly? conHieuLucNgay, CancellationToken ct = default);
    Task<NguoiKyDaiDienDto> TaoAsync(ThongTinNguoiKyLenh lenh, CancellationToken ct = default);
    Task<NguoiKyDaiDienDto> CapNhatAsync(int id, string rowVersion, ThongTinNguoiKyLenh lenh, CancellationToken ct = default);
    Task<NguoiKyDaiDienDto> DatMacDinhAsync(int id, string rowVersion, CancellationToken ct = default);
    Task<NguoiKyDaiDienDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default);

    /// <summary>FR-KY-02: người ký phải đang hoạt động và còn hiệu lực tại ngày ký dự kiến – lỗi <c>NGUOI_KY_HET_HIEU_LUC</c>.</summary>
    Task KiemTraConHieuLucAsync(int id, DateOnly ngayKy, CancellationToken ct = default);
}

public sealed class NguoiKyDaiDienService(IAppDbContext db, ICurrentUser user, TimeProvider time) : INguoiKyDaiDienService
{
    public const int DoDaiTen = 150;

    public async Task<IReadOnlyList<NguoiKyDaiDienDto>> DanhSachAsync(DateOnly? conHieuLucNgay, CancellationToken ct = default)
    {
        // Người lập HĐ (chọn người ký khi in) hoặc người quản lý mẫu – attribute không diễn đạt được "hoặc".
        if (!user.CoQuyen(DanhSachQuyen.HopDongQuanLy) && !user.CoQuyen(DanhSachQuyen.MauVanBanQuanLy))
            throw new LoiNghiepVuException(MaLoiHopDong.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

        var q = db.NguoiKyDaiDien.AsNoTracking();
        if (conHieuLucNgay is { } ngay)
            q = q.Where(x => x.DangHoatDong && x.HieuLucTu <= ngay && (x.HieuLucDen == null || x.HieuLucDen >= ngay));
        var ds = await q.OrderByDescending(x => x.LaMacDinh).ThenByDescending(x => x.DangHoatDong).ThenBy(x => x.HoTen)
            .ToListAsync(ct);
        return [.. ds.Select(NguoiKyDaiDienDto.Tu)];
    }

    public async Task<NguoiKyDaiDienDto> TaoAsync(ThongTinNguoiKyLenh lenh, CancellationToken ct = default)
    {
        var x = new NguoiKyDaiDien { HoTen = "", ChucVu = "" };
        await GanAsync(x, lenh, ct);
        x.LaMacDinh = !await db.NguoiKyDaiDien.AnyAsync(n => n.LaMacDinh, ct);
        db.NguoiKyDaiDien.Add(x);
        await db.LuuCoKiemTraAsync(ct);
        return NguoiKyDaiDienDto.Tu(x);
    }

    public async Task<NguoiKyDaiDienDto> CapNhatAsync(int id, string rowVersion, ThongTinNguoiKyLenh lenh, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        await db.LuuCoKiemTraAsync(ct);
        return NguoiKyDaiDienDto.Tu(x);
    }

    public Task<NguoiKyDaiDienDto> DatMacDinhAsync(int id, string rowVersion, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var x = await TimAsync(id, c);
            db.KiemTra(x, rowVersion);
            if (x.LaMacDinh) return NguoiKyDaiDienDto.Tu(x);
            if (!x.DangHoatDong || !x.ConHieuLuc(time.HomNay()))
                throw new LoiNghiepVuException(MaLoiHopDong.NguoiKyHetHieuLuc, "Người ký đã ngừng hoặc hết hiệu lực.");

            // Unique lọc LaMacDinh = 1 ⇒ phải bỏ cờ người cũ (lưu) trước khi đặt người mới.
            var cu = await db.NguoiKyDaiDien.Where(n => n.LaMacDinh).ToListAsync(c);
            foreach (var n in cu) n.LaMacDinh = false;
            await db.SaveChangesAsync(c);
            x.LaMacDinh = true;
            await db.LuuCoKiemTraAsync(c);
            return NguoiKyDaiDienDto.Tu(x);
        }, ct);

    public async Task<NguoiKyDaiDienDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        if (!dangHoatDong && x.LaMacDinh)
            throw new LoiNghiepVuException(MaLoiHopDong.NguoiKyDangMacDinh,
                "Không thể ngừng người ký mặc định. Vui lòng đặt người khác làm mặc định trước.");
        x.DangHoatDong = dangHoatDong;
        await db.LuuCoKiemTraAsync(ct);
        return NguoiKyDaiDienDto.Tu(x);
    }

    public async Task KiemTraConHieuLucAsync(int id, DateOnly ngayKy, CancellationToken ct = default)
    {
        var x = await db.NguoiKyDaiDien.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, ct)
            ?? throw LoiKhongTimThay();
        if (!x.DangHoatDong || !x.ConHieuLuc(ngayKy))
            throw new LoiNghiepVuException(MaLoiHopDong.NguoiKyHetHieuLuc,
                $"Người ký {x.HoTen} không còn hiệu lực vào ngày {ngayKy:dd/MM/yyyy}.");
    }

    private async Task GanAsync(NguoiKyDaiDien x, ThongTinNguoiKyLenh lenh, CancellationToken ct)
    {
        var soUyQuyen = KiemTra.TuyChon(lenh.SoGiayUyQuyen, "số giấy ủy quyền", 100);
        if (!lenh.LaDaiDienPhapLuat && soUyQuyen is null)
            throw new LoiNghiepVuException(MaLoiHopDong.ThieuGiayUyQuyen,
                "Người ký không phải người đại diện theo pháp luật phải có giấy ủy quyền.");
        if (lenh.HieuLucDen is { } den && den < lenh.HieuLucTu)
            throw new LoiNghiepVuException("KHOANG_NGAY_KHONG_HOP_LE", "Ngày hết hiệu lực phải sau hoặc bằng ngày bắt đầu.");
        if (lenh.NhanVienId is { } nvId && !await db.NhanVien.AnyAsync(n => n.Id == nvId, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Nhân viên liên kết không tồn tại.");

        x.HoTen = KiemTra.BatBuoc(lenh.HoTen, "họ tên người ký", DoDaiTen);
        x.ChucVu = KiemTra.BatBuoc(lenh.ChucVu, "chức vụ", DoDaiTen);
        x.NhanVienId = lenh.NhanVienId;
        x.LaDaiDienPhapLuat = lenh.LaDaiDienPhapLuat;
        x.SoGiayUyQuyen = lenh.LaDaiDienPhapLuat ? null : soUyQuyen;
        x.NgayUyQuyen = lenh.LaDaiDienPhapLuat ? null : lenh.NgayUyQuyen;
        x.HieuLucTu = lenh.HieuLucTu;
        x.HieuLucDen = lenh.HieuLucDen;
    }

    private async Task<NguoiKyDaiDien> TimAsync(int id, CancellationToken ct) =>
        await db.NguoiKyDaiDien.FirstOrDefaultAsync(n => n.Id == id, ct) ?? throw LoiKhongTimThay();

    private static LoiNghiepVuException LoiKhongTimThay() =>
        new(MaLoiHopDong.KhongTimThay, "Người ký đại diện không tồn tại.");
}
