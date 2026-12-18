using HotelHR.Domain.Common;

namespace HotelHR.Application.Common.Tep;

/// <summary>Kiểm tra đuôi & dung lượng tệp theo tham số hệ thống (BR-11).</summary>
public interface IKiemTraTepService
{
    /// <exception cref="LoiNghiepVuException"><c>TEP_SAI_DINH_DANG</c> / <c>TEP_VUOT_DUNG_LUONG</c>.</exception>
    Task KiemTraAsync(string tenFile, long kichThuoc, bool laAnhDaiDien = false, CancellationToken ct = default);
}

public sealed class KiemTraTepService(IThamSoService thamSo) : IKiemTraTepService
{
    /// <summary>Ảnh đại diện chỉ nhận ảnh raster phổ biến (BR-11) – là quy tắc định dạng, không phải tham số vận hành.</summary>
    private static readonly string[] DuoiAnhDaiDien = ["jpg", "jpeg", "png"];

    private const long BytePerMB = 1024 * 1024;

    public async Task KiemTraAsync(string tenFile, long kichThuoc, bool laAnhDaiDien = false, CancellationToken ct = default)
    {
        var duoi = Path.GetExtension(tenFile).TrimStart('.').ToLowerInvariant();
        var duoiHopLe = laAnhDaiDien
            ? DuoiAnhDaiDien
            : await thamSo.LayDanhSachAsync(MaThamSo.TepDuoiChoPhep, ct: ct);
        if (duoi.Length == 0 || !duoiHopLe.Contains(duoi))
            throw new LoiNghiepVuException("TEP_SAI_DINH_DANG", "Định dạng tệp không được hỗ trợ.");

        var gioiHanMB = await thamSo.LaySoNguyenAsync(
            laAnhDaiDien ? MaThamSo.AnhDaiDienDungLuongMB : MaThamSo.TepDungLuongMB, ct: ct);
        if (kichThuoc <= 0 || kichThuoc > gioiHanMB * BytePerMB)
            throw new LoiNghiepVuException("TEP_VUOT_DUNG_LUONG", "Tệp vượt dung lượng cho phép.");
    }
}
