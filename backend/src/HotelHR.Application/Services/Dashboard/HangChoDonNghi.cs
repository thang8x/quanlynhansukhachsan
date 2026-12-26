using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Dashboard;

/// <summary>Mục "Nghỉ phép" của hàng chờ duyệt (module-4/05 §3.10) – đơn người xem duyệt được ở cấp hiện tại.</summary>
public sealed class HangChoDonNghi(IAppDbContext db, ICurrentUser user, IDonNghiTruyVanService don)
{
    public bool CoQuyen => user.CoQuyen(DanhSachQuyen.DonDuyet) || user.CoQuyen(DanhSachQuyen.DonDuyetCap2);

    /// <param name="loaiDon">NghiPhep (4C), DangKyOT (4D), DoiCa (M5 – 5B) hoặc GiaiTrinhChamCong (5C).</param>
    public async Task<(int SoLuong, IReadOnlyList<MucChoDuyet> Muc)> LayAsync(int soMuc, CancellationToken ct,
        LoaiDon loaiDon = LoaiDon.NghiPhep)
    {
        var loaiYeuCau = loaiDon switch
        {
            LoaiDon.DangKyOT => LoaiYeuCauDuyet.TangCa,
            LoaiDon.DoiCa => LoaiYeuCauDuyet.DoiCa,
            LoaiDon.GiaiTrinhChamCong => LoaiYeuCauDuyet.GiaiTrinhChamCong,
            _ => LoaiYeuCauDuyet.NghiPhep,
        };
        var ds = await don.ChoDuyetAsync([loaiDon], null, ct);
        var dau = ds.Take(soMuc).ToList();
        var ids = dau.Select(x => x.NhanVienId).Distinct().ToList();
        var ten = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => n.HoTen, ct);
        return (ds.Count, [.. dau.Select(x => new MucChoDuyet(x.Id, loaiYeuCau,
            ten.GetValueOrDefault(x.NhanVienId) ?? string.Empty, ten.GetValueOrDefault(x.NhanVienId) ?? string.Empty,
            x.NgayGui, null, x.TrangThai == TrangThaiDon.ChoGMDuyet ? "Chờ GM duyệt" : "Chờ duyệt"))]);
    }
}
