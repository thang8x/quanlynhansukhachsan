using HotelHR.Application.Common;
using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu đợt 3D: phụ lục, quy trình duyệt phụ lục, mẫu in phụ lục.</summary>
public static class PhuLucMau
{
    /// <summary>Đồng hồ host 17/12/2026; HĐ hiệu lực mặc định 01/01/2026 – 31/12/2027 (lương CB 9tr, LHQ 1tr, ăn ca 730k).</summary>
    public static readonly DateOnly HomNay = new(2026, 12, 17);
    public static readonly DateOnly TuHd = new(2026, 1, 1);
    public static readonly DateOnly DenHd = new(2027, 12, 31);

    public static string Rv(PhuLucDto pl) => DongThoi.MaHoa(pl.RowVersionGoc);

    public static PhuLucLenh LenhPl(DateOnly hieuLuc, decimal? coBan = 10_000_000m, decimal? hieuQua = null,
        decimal? baoHiem = null, IReadOnlyList<PhuCapLenh>? phuCap = null, string? noiDung = null) =>
        new(hieuLuc, hieuLuc, coBan, hieuQua, baoHiem, phuCap ?? [], noiDung);

    public static Task<KetQuaLuuPhuLucDto> TaoPlAsync(SqliteTestHost host, int hdId, PhuLucLenh lenh) =>
        DungAsync<IPhuLucService, KetQuaLuuPhuLucDto>(host, s => s.TaoAsync(hdId, lenh));

    public static Task<PhuLucDto> QtAsync(SqliteTestHost host, Func<IQuyTrinhPhuLucService, Task<PhuLucDto>> thaoTac) =>
        DungAsync(host, thaoTac);

    public static Task<PhuLucDto> ChiTietPlAsync(SqliteTestHost host, int id) =>
        DungAsync<IPhuLucTruyVanService, PhuLucDto>(host, s => s.ChiTietAsync(id));

    public static Task DangNhapGmAsync(SqliteTestHost host) => DangNhapAsync(host, "gm.test", null,
        (DanhSachQuyen.HopDongDuyet, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan));

    /// <summary>Lập → trình → GM duyệt ⇒ phụ lục <c>CHO_KY</c>; đăng nhập lại HR (có quyền mẫu văn bản) khi xong.</summary>
    public static async Task<PhuLucDto> PhuLucChoKyAsync(SqliteTestHost host, int hdId, PhuLucLenh lenh)
    {
        var pl = (await TaoPlAsync(host, hdId, lenh)).PhuLuc;
        pl = await QtAsync(host, s => s.TrinhDuyetAsync(pl.Id, Rv(pl), null));
        await DangNhapGmAsync(host);
        pl = await QtAsync(host, s => s.DuyetAsync(pl.Id, Rv(pl), null));
        await InVanBanMau.DangNhapHrAsync(host);
        return pl;
    }

    /// <summary>Tải mẫu phụ lục khởi đầu làm mặc định.</summary>
    public static async Task<KetQuaLuuMauVanBanDto> TaiMauPhuLucAsync(SqliteTestHost host)
    {
        await using var scope = host.CreateScope();
        var bytes = scope.ServiceProvider.GetRequiredService<ITronVanBan>().TaoVanBan(MauKhoiDauPhuLuc.Khoi());
        return await scope.ServiceProvider.GetRequiredService<IMauVanBanService>().TaiLenAsync(
            new ThongTinMauVanBanLenh("Mẫu phụ lục", LoaiVanBan.PhuLuc, null, true, null),
            new TepTaiLen("pl.docx", bytes.LongLength, new MemoryStream(bytes)));
    }
}
