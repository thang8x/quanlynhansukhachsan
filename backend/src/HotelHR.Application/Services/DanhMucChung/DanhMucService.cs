using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DanhMucChung;

/// <summary>Danh mục dùng chung (FR-DM-01…03, PRD §3.5). Không xóa cứng – chỉ ngừng / kích hoạt lại.</summary>
public interface IDanhMucService
{
    Task<IReadOnlyList<LoaiDanhMucDto>> DanhSachLoaiAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DanhMucDto>> TheoLoaiAsync(string maLoai, bool chiDangHoatDong, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, DanhMucDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <summary>
    /// BR-08: mục phải thuộc đúng loại; mục đã ngừng chỉ được giữ nếu là giá trị cũ (<paramref name="giaTriCu"/>).
    /// </summary>
    /// <exception cref="LoiNghiepVuException"><c>DANH_MUC_SAI_LOAI</c>.</exception>
    Task KiemTraThuocLoaiAsync(int? id, string maLoai, int? giaTriCu = null, CancellationToken ct = default);

    Task<DanhMucDto> TaoAsync(TaoDanhMucLenh lenh, CancellationToken ct = default);
    Task<DanhMucDto> CapNhatAsync(CapNhatDanhMucLenh lenh, CancellationToken ct = default);
    Task<DanhMucDto> NgungAsync(int id, bool ngung, CancellationToken ct = default);
}

public sealed class DanhMucService(IAppDbContext db) : IDanhMucService
{
    public const int DoDaiMa = 50;
    public const int DoDaiTen = 200;
    public const int DoDaiTenVietTat = 50;
    public const int DoDaiMoTa = 500;

    public async Task<IReadOnlyList<LoaiDanhMucDto>> DanhSachLoaiAsync(CancellationToken ct = default) =>
        await db.LoaiDanhMuc.AsNoTracking()
            .OrderBy(l => l.Id)
            .Select(l => new LoaiDanhMucDto(l.Id, l.Ma, l.Ten, l.ChoPhepThem, l.DanhMuc.Count))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DanhMucDto>> TheoLoaiAsync(
        string maLoai, bool chiDangHoatDong, CancellationToken ct = default)
    {
        var ds = await db.DanhMuc.AsNoTracking()
            .Where(d => d.LoaiDanhMuc.Ma == maLoai && (!chiDangHoatDong || d.DangHoatDong))
            .OrderBy(d => d.ThuTu).ThenBy(d => d.Ten)
            .ToListAsync(ct);
        return [.. ds.Select(DanhMucDto.Tu)];
    }

    public async Task<IReadOnlyDictionary<int, DanhMucDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.DanhMuc.AsNoTracking().Where(d => dsId.Contains(d.Id)).ToListAsync(ct);
        return ds.ToDictionary(d => d.Id, DanhMucDto.Tu);
    }

    public async Task KiemTraThuocLoaiAsync(int? id, string maLoai, int? giaTriCu = null, CancellationToken ct = default)
    {
        if (id is not int giaTri || giaTri == giaTriCu) return;
        var hopLe = await db.DanhMuc.AnyAsync(d => d.Id == giaTri && d.LoaiDanhMuc.Ma == maLoai && d.DangHoatDong, ct);
        if (!hopLe)
            throw new LoiNghiepVuException("DANH_MUC_SAI_LOAI", "Giá trị danh mục không hợp lệ.");
    }

    public async Task<DanhMucDto> TaoAsync(TaoDanhMucLenh lenh, CancellationToken ct = default)
    {
        var loai = await db.LoaiDanhMuc.FirstOrDefaultAsync(l => l.Ma == lenh.MaLoai, ct)
            ?? throw new LoiNghiepVuException("LOAI_DANH_MUC_KHONG_TON_TAI", "Loại danh mục không tồn tại.");
        DamBaoChoPhepThem(loai);

        var ma = KiemTra.BatBuoc(lenh.Ma, "mã", DoDaiMa);
        await DamBaoMaChuaDungAsync(loai.Id, ma, null, ct);

        var thuTu = lenh.ThuTu
            ?? (await db.DanhMuc.Where(d => d.LoaiDanhMucId == loai.Id).MaxAsync(d => (int?)d.ThuTu, ct) ?? 0) + 1;
        var muc = new DanhMuc
        {
            LoaiDanhMucId = loai.Id,
            Ma = ma,
            Ten = KiemTra.BatBuoc(lenh.Ten, "tên", DoDaiTen),
            TenVietTat = KiemTra.TuyChon(lenh.TenVietTat, "tên viết tắt", DoDaiTenVietTat),
            ThuTu = thuTu,
            MoTa = KiemTra.TuyChon(lenh.MoTa, "mô tả", DoDaiMoTa),
        };
        db.DanhMuc.Add(muc);
        await db.SaveChangesAsync(ct);
        return DanhMucDto.Tu(muc);
    }

    public async Task<DanhMucDto> CapNhatAsync(CapNhatDanhMucLenh lenh, CancellationToken ct = default)
    {
        var muc = await TimAsync(lenh.Id, ct);
        DamBaoChoPhepThem(muc.LoaiDanhMuc);
        db.KiemTra(muc, lenh.RowVersion);

        var ma = KiemTra.BatBuoc(lenh.Ma, "mã", DoDaiMa);
        if (LaMucHeThong(muc) && ma != muc.Ma)
            throw new LoiNghiepVuException(MaLoiMucHeThong, "Mục hệ thống không đổi được mã hoặc ngừng hoạt động.");
        await DamBaoMaChuaDungAsync(muc.LoaiDanhMucId, ma, muc.Id, ct);

        muc.Ma = ma;
        muc.Ten = KiemTra.BatBuoc(lenh.Ten, "tên", DoDaiTen);
        muc.TenVietTat = KiemTra.TuyChon(lenh.TenVietTat, "tên viết tắt", DoDaiTenVietTat);
        muc.ThuTu = lenh.ThuTu;
        muc.MoTa = KiemTra.TuyChon(lenh.MoTa, "mô tả", DoDaiMoTa);
        await db.LuuCoKiemTraAsync(ct);
        return DanhMucDto.Tu(muc);
    }

    /// <summary>Ngừng: mục ẩn khỏi ô chọn cho dữ liệu mới, dữ liệu cũ vẫn hiển thị tên (FR-DM-03, BR-08).</summary>
    public async Task<DanhMucDto> NgungAsync(int id, bool ngung, CancellationToken ct = default)
    {
        var muc = await TimAsync(id, ct);
        DamBaoChoPhepThem(muc.LoaiDanhMuc);
        if (ngung && LaMucHeThong(muc))
            throw new LoiNghiepVuException(MaLoiMucHeThong, "Mục hệ thống không đổi được mã hoặc ngừng hoạt động.");
        muc.DangHoatDong = !ngung;
        await db.SaveChangesAsync(ct);
        return DanhMucDto.Tu(muc);
    }

    private async Task<DanhMuc> TimAsync(int id, CancellationToken ct) =>
        await db.DanhMuc.Include(d => d.LoaiDanhMuc).FirstOrDefaultAsync(d => d.Id == id, ct)
        ?? throw new LoiNghiepVuException("DANH_MUC_KHONG_TON_TAI", "Mục danh mục không tồn tại.");

    public const string MaLoiMucHeThong = "DANH_MUC_HE_THONG";

    /// <summary>Mục code dùng cố định (vd. TU_CHOI_DE_NGHI) – không ngừng, không đổi mã.</summary>
    private static bool LaMucHeThong(DanhMuc muc) =>
        MaDanhMucHeThong.KhongNgungDuoc.Any(x => x.Loai == muc.LoaiDanhMuc.Ma && x.Ma == muc.Ma);

    private static void DamBaoChoPhepThem(LoaiDanhMuc loai)
    {
        if (!loai.ChoPhepThem)
            throw new LoiNghiepVuException("LOAI_DANH_MUC_KHONG_CHO_THEM", "Loại danh mục này không cho thêm mục.");
    }

    private async Task DamBaoMaChuaDungAsync(int loaiId, string ma, int? boQuaId, CancellationToken ct)
    {
        if (await db.DanhMuc.AnyAsync(d => d.LoaiDanhMucId == loaiId && d.Ma == ma && d.Id != boQuaId, ct))
            throw new LoiNghiepVuException("MA_DANH_MUC_DA_TON_TAI", "Mã đã tồn tại trong danh mục.");
    }
}
