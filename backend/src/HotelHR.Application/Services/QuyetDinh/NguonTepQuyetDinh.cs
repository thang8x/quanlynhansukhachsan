using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>
/// Bản scan QĐ qua <c>GET /tep/quyet-dinh/{id}</c> (id = Id quyết định): <c>QUYET_DINH.XEM</c> và NV của QĐ trong phạm vi;
/// phạm vi cá nhân chỉ tải QĐ đã ký / đã áp dụng (như <c>quyetDinhCuaToi</c>).
/// </summary>
public sealed class NguonTepQuyetDinh(IAppDbContext db, IPhamViDuLieuService phamVi) : INguonTep
{
    public const string MaLoai = "quyet-dinh";

    public string Loai => MaLoai;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var qd = await db.QuyetDinhNhanSu.AsNoTracking()
            .Where(x => x.Id == id && x.DuongDanBanScan != null)
            .Select(x => new { x.NhanVienId, x.TrangThai, x.DuongDanBanScan, x.TenFileBanScan })
            .FirstOrDefaultAsync(ct);
        var phamViXem = phamVi.PhamVi(DanhSachQuyen.QuyetDinhXem);
        if (qd is null)
        {
            return phamViXem == PhamViDuLieu.ToanKhachSan
                ? null
                : throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        }
        if (phamViXem == PhamViDuLieu.CaNhan && qd.TrangThai is not (TrangThaiQuyetDinh.DaKy or TrangThaiQuyetDinh.DaApDung))
            throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        await phamVi.DamBaoTrongPhamViAsync(qd.NhanVienId, DanhSachQuyen.QuyetDinhXem, ct);
        return new ThongTinTep(qd.DuongDanBanScan!, qd.TenFileBanScan ?? "ban-scan", null);
    }
}
