using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Query <c>goiYGioOT</c> (module-5/04 §2.3): gợi ý giờ xác nhận OT theo giờ quét – người duyệt được NV (B / T).</summary>
public interface IGoiYGioOTService
{
    Task<GoiYGioOTDto> GoiYAsync(int phieuOTId, CancellationToken ct = default);
}

public sealed class GoiYGioOTService(IAppDbContext db, QuyenDonNghi quyen, ChuyenDoiPhieuOT chuyenDoi,
    IGioThucTeNguon gioThucTe, TimeProvider time) : IGoiYGioOTService
{
    public async Task<GoiYGioOTDto> GoiYAsync(int phieuOTId, CancellationToken ct = default)
    {
        var p = await db.PhieuOT.AsNoTracking().FirstOrDefaultAsync(x => x.Id == phieuOTId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Phiếu OT không tồn tại.");
        var tt = chuyenDoi.ThongTin(p);
        var bc = await quyen.TaiAsync([tt], ct);
        if (!bc.CoQuyenDuyetNv(tt)) throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Bạn không có quyền với phiếu này.");

        var q = await gioThucTe.LayGioThucTeAsync(p.NhanVienId, p.NgayOT, ct);
        var goiY = DoiChieuGioOT.GoiY(time.SangDiaPhuong(p.ThoiDiemBatDau), time.SangDiaPhuong(p.ThoiDiemKetThuc), q);
        return new GoiYGioOTDto(
            q is null ? null : time.SangUtc(q.Vao),
            q is null ? null : time.SangUtc(q.Ra),
            goiY is { } g ? TimeOnly.FromDateTime(g.Tu) : null,
            goiY is { } g2 ? TimeOnly.FromDateTime(g2.Den) : null);
    }
}
