namespace HotelHR.Domain.Enums;

/// <summary>
/// Hành động trên phiếu nhu cầu / hồ sơ / đề nghị tuyển dụng – vừa là nhãn của máy trạng thái (D10),
/// vừa ghi vào <c>LichSuXuLyTuyenDung</c>. Chỉ nối cuối.
/// </summary>
public enum HanhDongTuyenDung
{
    Tao = 1,
    Gui = 2,
    ThamDinhDat = 3,
    TraLai = 4,
    Duyet = 5,
    TuChoi = 6,
    TamDung = 7,
    MoLai = 8,
    Dong = 9,
    Huy = 10,
    ChuyenTrangThai = 11,
    TiepNhan = 12,
    HuyTiepNhan = 13,
    AnDanh = 14,
    SaoChep = 15,
    CapNhat = 16,
    GhiNhanPhanHoi = 17,
    DatLichPhongVan = 18,
    TaoDeNghi = 19,
    /// <summary>Gửi kèm chuyển thẳng sang chờ duyệt: phiếu do người có quyền thẩm định lập; đề nghị cần GM duyệt (BR-23).</summary>
    GuiDuyet = 20,
}
