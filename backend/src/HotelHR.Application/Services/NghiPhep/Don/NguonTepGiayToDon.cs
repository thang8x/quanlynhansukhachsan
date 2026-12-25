using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>
/// Tải giấy tờ đơn nghỉ qua <c>GET /tep/giay-to-don/{donTuId}</c> (module-4/03 §7): người gửi / người lập,
/// hoặc <c>DON.XEM</c> có NV của đơn trong phạm vi. Không tồn tại / ngoài phạm vi ⇒ KHONG_DU_QUYEN (không lộ sự tồn tại).
/// </summary>
public sealed class NguonTepGiayToDon(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi) : INguonTep
{
    public const string MaLoai = "giay-to-don";

    public string Loai => MaLoai;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var don = await db.DonTu.AsNoTracking().Where(d => d.Id == id && d.TaiLieu != null)
            .Select(d => new
            {
                d.NhanVienId, d.NguoiLapId,
                Tep = new ThongTinTep(d.TaiLieu!.DuongDan, d.TaiLieu.TenFile, d.TaiLieu.KieuNoiDung),
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        var cuaToi = user.NhanVienId is int me && (me == don.NhanVienId || me == don.NguoiLapId);
        if (!cuaToi) await phamVi.DamBaoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonXem, ct);
        return don.Tep;
    }
}
