using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using Microsoft.AspNetCore.StaticFiles;

namespace HotelHR.Api.Endpoints;

/// <summary>
/// Tải tệp có kiểm quyền (D5): <c>GET /tep/{loai}/{id}</c>. Tệp không phục vụ dạng static – mỗi <see cref="INguonTep"/>
/// tự kiểm quyền/phạm vi. 401 chưa đăng nhập · 403 thiếu quyền · 404 không có bản ghi hoặc tệp đã mất.
/// </summary>
public static class TepEndpoints
{
    private static readonly FileExtensionContentTypeProvider KieuNoiDungTheoDuoi = new();

    public static IEndpointRouteBuilder MapTepEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tep/{loai}/{id:int}", TaiTepAsync).RequireAuthorization();
        return app;
    }

    private static async Task<IResult> TaiTepAsync(
        string loai, int id, IEnumerable<INguonTep> dsNguon, ILuuTruTep luuTru, CancellationToken ct)
    {
        var nguon = dsNguon.FirstOrDefault(n => n.Loai == loai);
        if (nguon is null) return Results.NotFound();

        ThongTinTep? tep;
        try
        {
            tep = await nguon.LayAsync(id, ct);
        }
        catch (LoiNghiepVuException ex) when (ex.Ma == "KHONG_DU_QUYEN")
        {
            return Results.Forbid();
        }
        if (tep is null) return Results.NotFound();
        if (tep.NoiDung is { } trongBoNho)
            return Results.File(trongBoNho, tep.KieuNoiDung ?? "application/octet-stream", tep.TenFile);

        var noiDung = await luuTru.MoDocAsync(tep.DuongDan, ct);
        if (noiDung is null) return Results.NotFound();

        var kieu = tep.KieuNoiDung
            ?? (KieuNoiDungTheoDuoi.TryGetContentType(tep.TenFile, out var k) ? k : "application/octet-stream");
        return Results.File(noiDung, kieu, tep.TenFile, enableRangeProcessing: true);
    }
}
