namespace HotelHR.Application.Common.VanBan;

/// <summary>Một thẻ <c>{{…}}</c> tìm thấy trong mẫu.</summary>
/// <param name="Ten">Tên trường kể cả bộ định dạng (vd. <c>HD.LuongCoBan:chu</c>); thẻ lặp / điều kiện ghi <c>#PhuCap</c>, <c>?HD.NgayHetHan</c>.</param>
/// <param name="VongLap">Tên vòng lặp bao quanh (vd. <c>PhuCap</c>) – null khi ở ngoài vòng lặp.</param>
public sealed record TheTron(string Ten, string? VongLap);

/// <param name="NoiDung">Tệp .docx sau khi chuẩn hóa run (mỗi thẻ nằm trọn trong một đoạn văn bản).</param>
public sealed record KetQuaPhanTichMau(byte[] NoiDung, IReadOnlyList<TheTron> The);

/// <summary>Dữ liệu trộn: trường đơn và danh sách phần tử của từng vòng lặp (giá trị đã định dạng sẵn).</summary>
/// <remarks>
/// Khóa có thể kèm bộ định dạng (<c>HD.NgayKy:ngay-dai</c>). Không có khóa ⇒ giữ nguyên thẻ (trường không nhận diện);
/// có khóa nhưng giá trị null ⇒ để trống.
/// </remarks>
public sealed record DuLieuTron(
    IReadOnlyDictionary<string, string?> Truong,
    IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string?>>> VongLap);

/// <summary>Khối nội dung đơn giản để sinh văn bản .docx mới (mẫu khởi đầu).</summary>
public abstract record KhoiVanBan;

public sealed record DoanVan(string NoiDung, bool Dam = false, bool CanGiua = false, int CoChu = 12) : KhoiVanBan;

/// <param name="Dong">Mỗi dòng là danh sách ô; dòng đầu là tiêu đề khi <paramref name="CoTieuDe"/>.</param>
public sealed record BangVanBan(IReadOnlyList<IReadOnlyList<string>> Dong, bool CoTieuDe = true) : KhoiVanBan;

/// <summary>
/// Trộn văn bản Word bằng OpenXML (D4). Cú pháp: <c>{{Truong}}</c>, <c>{{Truong:dinh-dang}}</c>,
/// lặp <c>{{#Ten}}…{{/Ten}}</c> (trong một dòng bảng ⇒ nhân dòng; ở các đoạn riêng ⇒ nhân đoạn),
/// điều kiện <c>{{?Truong}}…{{/Truong}}</c> (ẩn khi trường rỗng). Không lồng vòng lặp / điều kiện.
/// </summary>
public interface ITronVanBan
{
    /// <exception cref="LoiNghiepVuException"><c>MAU_KHONG_DOC_DUOC</c>, <c>MAU_VONG_LAP_KHONG_HOP_LE</c>.</exception>
    KetQuaPhanTichMau PhanTich(byte[] docx);

    /// <param name="chanTrang">Dòng nhận diện thêm vào chân trang mọi trang (số HĐ · lần in · mã) – null bỏ qua.</param>
    byte[] Tron(byte[] mau, DuLieuTron duLieu, string? chanTrang);

    /// <summary>Sinh tệp .docx mới từ các khối (mẫu khởi đầu).</summary>
    byte[] TaoVanBan(IReadOnlyList<KhoiVanBan> khoi);
}

/// <summary>Chuyển .docx sang PDF (D5) – LibreOffice headless khi được cấu hình.</summary>
public interface IBoChuyenPdf
{
    bool CoCauHinh { get; }

    /// <returns>null khi chưa cấu hình, lỗi hoặc quá thời gian (người gọi trả .docx + cảnh báo W6006).</returns>
    Task<byte[]?> ChuyenAsync(byte[] docx, CancellationToken ct = default);
}
