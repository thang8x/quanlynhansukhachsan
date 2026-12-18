using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>
/// Tải tài liệu đính kèm hồ sơ nhân viên qua <c>GET /tep/tai-lieu/{id}</c>: người xem phải có
/// <c>NHAN_VIEN.XEM</c> và NV chủ sở hữu nằm trong phạm vi (TBP – bộ phận mình gồm con; NV – hồ sơ của chính mình).
/// </summary>
public sealed class NguonTepTaiLieu(IAppDbContext db, IPhamViDuLieuService phamVi) : INguonTep
{
    public const string MaLoai = "tai-lieu";

    public string Loai => MaLoai;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var tep = await db.TaiLieu.AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new { t.NhanVienId, Tep = new ThongTinTep(t.DuongDan, t.TenFile, t.KieuNoiDung) })
            .FirstOrDefaultAsync(ct);
        if (tep is null)
        {
            // Không phân biệt "không tồn tại" với "ngoài phạm vi" trừ khi người xem thấy toàn KS (FR-PV-02).
            return phamVi.PhamVi(DanhSachQuyen.NhanVienXem) == PhamViDuLieu.ToanKhachSan
                ? null
                : throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        }

        await phamVi.DamBaoTrongPhamViAsync(tep.NhanVienId, DanhSachQuyen.NhanVienXem, ct);
        return tep.Tep;
    }
}
