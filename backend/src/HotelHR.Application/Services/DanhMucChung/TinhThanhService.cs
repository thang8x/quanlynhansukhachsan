using HotelHR.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DanhMucChung;

/// <summary>Danh mục tỉnh thành (FR-DM-04…05, PRD §3.5).</summary>
public interface ITinhThanhService
{
    /// <param name="baoGomDaSapNhap">false: 34 đơn vị hiện hành · true: thêm tên cũ (chọn nơi sinh / quê quán).</param>
    Task<IReadOnlyList<TinhThanhDto>> DanhSachAsync(bool baoGomDaSapNhap, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, TinhThanhDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);
    Task<TinhThanhDto> CapNhatAsync(CapNhatTinhThanhLenh lenh, CancellationToken ct = default);
}

public sealed class TinhThanhService(IAppDbContext db) : ITinhThanhService
{
    public const int DoDaiMa = 5;
    public const int DoDaiTen = 100;

    public async Task<IReadOnlyList<TinhThanhDto>> DanhSachAsync(bool baoGomDaSapNhap, CancellationToken ct = default)
    {
        var ds = await db.TinhThanh.AsNoTracking()
            .Where(t => baoGomDaSapNhap || t.ConHieuLuc)
            .OrderBy(t => t.ThuTu).ThenBy(t => t.Ten)
            .ToListAsync(ct);
        return [.. ds.Select(TinhThanhDto.Tu)];
    }

    public async Task<IReadOnlyDictionary<int, TinhThanhDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default)
    {
        var ds = await db.TinhThanh.AsNoTracking().Where(t => dsId.Contains(t.Id)).ToListAsync(ct);
        return ds.ToDictionary(t => t.Id, TinhThanhDto.Tu);
    }

    /// <summary>
    /// Sửa tên/mã; đánh dấu hết hiệu lực bắt buộc chọn đơn vị tiếp nhận đang hiệu lực (khi có văn bản thay đổi địa giới).
    /// Dữ liệu NV đã trỏ tới đơn vị cũ giữ nguyên.
    /// </summary>
    public async Task<TinhThanhDto> CapNhatAsync(CapNhatTinhThanhLenh lenh, CancellationToken ct = default)
    {
        var tinh = await db.TinhThanh.FirstOrDefaultAsync(t => t.Id == lenh.Id, ct)
            ?? throw new LoiNghiepVuException("TINH_THANH_KHONG_TON_TAI", "Tỉnh/thành không tồn tại.");
        db.KiemTra(tinh, lenh.RowVersion);

        var ma = KiemTra.BatBuoc(lenh.Ma, "mã", DoDaiMa);
        var ten = KiemTra.BatBuoc(lenh.Ten, "tên", DoDaiTen);

        if (lenh.ConHieuLuc)
        {
            if (await db.TinhThanh.AnyAsync(t => t.ConHieuLuc && t.Ma == ma && t.Id != tinh.Id, ct))
                throw new LoiNghiepVuException("MA_TINH_THANH_DA_TON_TAI", "Mã tỉnh/thành đã được đơn vị khác sử dụng.");
            tinh.SapNhapVaoId = null;
            tinh.NgayHetHieuLuc = null;
        }
        else
        {
            if (lenh.SapNhapVaoId is not int sapNhapVaoId)
                throw new LoiNghiepVuException("TINH_THANH_THIEU_DON_VI_SAP_NHAP", "Chọn đơn vị hành chính tiếp nhận sau sáp nhập.");
            var hopLe = sapNhapVaoId != tinh.Id
                && await db.TinhThanh.AnyAsync(t => t.Id == sapNhapVaoId && t.ConHieuLuc, ct);
            if (!hopLe)
                throw new LoiNghiepVuException("TINH_THANH_THIEU_DON_VI_SAP_NHAP", "Đơn vị tiếp nhận phải đang còn hiệu lực.");
            if (tinh.ConHieuLuc && await db.TinhThanh.AnyAsync(t => t.SapNhapVaoId == tinh.Id, ct))
                throw new LoiNghiepVuException("DU_LIEU_KHONG_HOP_LE",
                    "Đơn vị đang là nơi tiếp nhận của tên cũ khác – chuyển các tên cũ đó trước.");
            tinh.SapNhapVaoId = sapNhapVaoId;
            tinh.NgayHetHieuLuc = lenh.NgayHetHieuLuc;
        }

        tinh.Ma = ma;
        tinh.Ten = ten;
        tinh.ConHieuLuc = lenh.ConHieuLuc;
        await db.LuuCoKiemTraAsync(ct);
        return TinhThanhDto.Tu(tinh);
    }
}
