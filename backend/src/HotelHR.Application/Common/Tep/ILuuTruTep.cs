namespace HotelHR.Application.Common.Tep;

/// <summary>
/// Lưu trữ tệp nhị phân ngoài DB (D5). DB chỉ giữ đường dẫn tương đối do hàm này trả về.
/// Cài đặt hiện tại: thư mục cục bộ cấu hình được (<c>LuuTruTep:ThuMucGoc</c>); sau có thể thay bằng blob.
/// </summary>
public interface ILuuTruTep
{
    /// <param name="thuMuc">Nhóm logic, vd. <c>tai-lieu</c>, <c>anh-dai-dien</c> (chỉ chữ thường, số, gạch ngang).</param>
    /// <param name="tenFileGoc">Tên tệp người dùng tải lên – chỉ dùng lấy đuôi; tên lưu là GUID.</param>
    /// <returns>Đường dẫn tương đối dạng <c>thuMuc/yyyy/MM/guid.ext</c>.</returns>
    Task<string> LuuAsync(string thuMuc, string tenFileGoc, Stream noiDung, CancellationToken ct = default);

    /// <returns>null khi tệp không tồn tại.</returns>
    Task<Stream?> MoDocAsync(string duongDan, CancellationToken ct = default);

    /// <summary>Xóa tệp nếu có (không lỗi khi đã mất).</summary>
    Task XoaAsync(string duongDan, CancellationToken ct = default);
}

/// <summary>Tệp trả về cho endpoint tải xuống.</summary>
/// <param name="NoiDung">Có ⇒ trả thẳng nội dung trong bộ nhớ (tệp xuất), bỏ qua <paramref name="DuongDan"/>.</param>
public sealed record ThongTinTep(string DuongDan, string TenFile, string? KieuNoiDung, byte[]? NoiDung = null);

/// <summary>
/// Nguồn tệp theo loại của endpoint <c>GET /tep/{loai}/{id}</c> – mỗi loại tự kiểm quyền và phạm vi.
/// Thiếu quyền ⇒ ném <see cref="LoiNghiepVuException"/> mã <c>KHONG_DU_QUYEN</c> (endpoint trả 403).
/// </summary>
public interface INguonTep
{
    /// <summary>Đoạn <c>{loai}</c> trên URL, vd. <c>tai-lieu</c>.</summary>
    string Loai { get; }

    /// <returns>null khi bản ghi không tồn tại (404).</returns>
    Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default);
}
