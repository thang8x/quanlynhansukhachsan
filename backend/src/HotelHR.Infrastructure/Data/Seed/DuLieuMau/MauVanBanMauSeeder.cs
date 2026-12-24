using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// D3C.1 – 4 mẫu .docx chuẩn (HĐ thử việc, XĐTH – dùng chung thời vụ, KXĐTH, phụ lục) dựng từ mẫu khởi đầu, ghi rõ
/// "BẢN NHÁP" tới khi HR / pháp chế duyệt (Q-3F-03). Nạp qua <see cref="IMauVanBanService.TaiLenAsync"/> (có bước phân
/// tích trường) và <b>chỉ khi</b> loại tương ứng chưa có mẫu đang hoạt động – không đè mẫu HR đã tải lên.
/// </summary>
public sealed class MauVanBanMauSeeder(
    AppDbContext db, IMauVanBanService mauVanBan, ITronVanBan tron, ILogger<MauVanBanMauSeeder> logger)
{
    private const string BanNhap = "BẢN NHÁP – mẫu dựng sẵn, cần HR / pháp chế rà soát trước khi sử dụng";

    private sealed record Mau(string Ten, string TenFile, LoaiVanBan Loai, LoaiHopDong? LoaiHd, Func<IReadOnlyList<KhoiVanBan>> Khoi);

    private static readonly Mau[] DanhSach =
    [
        new("HĐ thử việc (mẫu chuẩn)", "Mau_HD_thu_viec.docx", LoaiVanBan.HopDong, LoaiHopDong.ThuViec, MauKhoiDauHopDong.Khoi),
        new("HĐ xác định thời hạn (mẫu chuẩn)", "Mau_HD_xac_dinh_thoi_han.docx", LoaiVanBan.HopDong,
            LoaiHopDong.XacDinhThoiHan, MauKhoiDauHopDong.Khoi),
        new("HĐ không xác định thời hạn (mẫu chuẩn)", "Mau_HD_khong_xac_dinh_thoi_han.docx", LoaiVanBan.HopDong,
            LoaiHopDong.KhongXacDinhThoiHan, MauKhoiDauHopDong.Khoi),
        new("Phụ lục hợp đồng (mẫu chuẩn)", "Mau_phu_luc_HD.docx", LoaiVanBan.PhuLuc, null, MauKhoiDauPhuLuc.Khoi),
    ];

    public async Task SeedAsync(CancellationToken ct = default)
    {
        foreach (var m in DanhSach)
        {
            // Mẫu HĐ không gắn loại (LoaiHopDong null) dùng cho mọi loại ⇒ coi như đã có.
            var daCo = await db.MauVanBan.AnyAsync(x => x.DangHoatDong && x.LoaiVanBan == m.Loai
                && (m.LoaiHd == null || x.LoaiHopDong == null || x.LoaiHopDong == m.LoaiHd), ct);
            if (daCo) continue;

            var bytes = tron.TaoVanBan([new DoanVan(BanNhap, Dam: true, CanGiua: true, CoChu: 10), .. m.Khoi()]);
            await using var stream = new MemoryStream(bytes);
            var kq = await mauVanBan.TaiLenAsync(
                new ThongTinMauVanBanLenh(m.Ten, m.Loai, m.LoaiHd, true, BanNhap),
                new TepTaiLen(m.TenFile, bytes.LongLength, stream), ct);
            logger.LogInformation("Đã nạp mẫu văn bản mẫu '{Ten}' (Id {Id}).", m.Ten, kq.MauVanBan.Id);
        }
    }
}
