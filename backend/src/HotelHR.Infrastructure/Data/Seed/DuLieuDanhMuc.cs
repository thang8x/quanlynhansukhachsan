using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>
/// Seed danh mục dùng chung. Id cố định theo thứ tự khai báo – chỉ THÊM vào cuối mỗi danh sách, không chèn giữa
/// (chèn giữa làm đổi Id của các mục sau và sinh migration cập nhật hàng loạt).
/// Người dùng sửa/thêm được trên UI; HR cần rà soát lại trước go-live.
/// </summary>
internal static class DuLieuDanhMuc
{
    private sealed record Muc(string Ma, string Ten, string? VietTat = null);

    private static readonly (int Id, string Ma, string Ten, Muc[] Muc)[] Loai =
    [
        (1, MaLoaiDanhMuc.DanToc, "Dân tộc", DanToc()),
        (2, MaLoaiDanhMuc.TonGiao, "Tôn giáo", TonGiao()),
        (3, MaLoaiDanhMuc.QuocTich, "Quốc tịch", QuocTich()),
        (4, MaLoaiDanhMuc.TrinhDoHocVan, "Trình độ học vấn", TrinhDo()),
        (5, MaLoaiDanhMuc.QuanHeGiaDinh, "Quan hệ gia đình", QuanHe()),
        (6, MaLoaiDanhMuc.NganHang, "Ngân hàng", NganHang()),
        (7, MaLoaiDanhMuc.LyDoNghiViec, "Lý do nghỉ việc", LyDoNghiViec()),
        (8, MaLoaiDanhMuc.NguonTuyenDung, "Nguồn tuyển dụng", NguonTuyenDung()),
        (9, MaLoaiDanhMuc.LyDoKhongTuyen, "Lý do không tuyển", LyDoKhongTuyen()),
        (10, MaLoaiDanhMuc.TieuChiPhongVan, "Tiêu chí phỏng vấn", TieuChiPhongVan()),
    ];

    /// <summary>Mỗi loại được cấp dải Id riêng (LoaiId × 1000) để thêm mục vào cuối không đụng loại khác.</summary>
    private const int DaiIdMoiLoai = 1000;

    public static IEnumerable<LoaiDanhMuc> LoaiDanhMuc() => Loai.Select(l => new LoaiDanhMuc
    {
        Id = l.Id, Ma = l.Ma, Ten = l.Ten, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });

    public static IEnumerable<DanhMuc> DanhMuc() => Loai.SelectMany(l => l.Muc.Select((m, i) => new DanhMuc
    {
        Id = l.Id * DaiIdMoiLoai + i + 1, LoaiDanhMucId = l.Id, Ma = m.Ma, Ten = m.Ten, TenVietTat = m.VietTat,
        ThuTu = i + 1, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    }));

    // 54 dân tộc theo danh mục của Tổng cục Thống kê (mã 01–54) + người nước ngoài.
    private static Muc[] DanToc() =>
    [
        new("01", "Kinh"), new("02", "Tày"), new("03", "Thái"), new("04", "Hoa"), new("05", "Khơ-me"),
        new("06", "Mường"), new("07", "Nùng"), new("08", "Hmông"), new("09", "Dao"), new("10", "Gia-rai"),
        new("11", "Ngái"), new("12", "Ê-đê"), new("13", "Ba-na"), new("14", "Xơ-đăng"), new("15", "Sán Chay"),
        new("16", "Cơ-ho"), new("17", "Chăm"), new("18", "Sán Dìu"), new("19", "Hrê"), new("20", "Mnông"),
        new("21", "Ra-glai"), new("22", "Xtiêng"), new("23", "Bru-Vân Kiều"), new("24", "Thổ"), new("25", "Giáy"),
        new("26", "Cơ-tu"), new("27", "Gié-Triêng"), new("28", "Mạ"), new("29", "Khơ-mú"), new("30", "Co"),
        new("31", "Ta-ôi"), new("32", "Chơ-ro"), new("33", "Kháng"), new("34", "Xinh-mun"), new("35", "Hà Nhì"),
        new("36", "Chu-ru"), new("37", "Lào"), new("38", "La Chí"), new("39", "La Ha"), new("40", "Phù Lá"),
        new("41", "La Hủ"), new("42", "Lự"), new("43", "Lô Lô"), new("44", "Chứt"), new("45", "Mảng"),
        new("46", "Pà Thẻn"), new("47", "Cơ Lao"), new("48", "Cống"), new("49", "Bố Y"), new("50", "Si La"),
        new("51", "Pu Péo"), new("52", "Brâu"), new("53", "Ơ Đu"), new("54", "Rơ-măm"),
        new("NN", "Người nước ngoài"),
    ];

    private static Muc[] TonGiao() =>
    [
        new("KHONG", "Không"), new("PHAT_GIAO", "Phật giáo"), new("CONG_GIAO", "Công giáo"), new("TIN_LANH", "Tin lành"),
        new("CAO_DAI", "Cao Đài"), new("HOA_HAO", "Phật giáo Hòa Hảo"), new("HOI_GIAO", "Hồi giáo"),
        new("BAHAI", "Tôn giáo Baha'i"), new("TINH_DO_CU_SI", "Tịnh độ Cư sĩ Phật hội Việt Nam"),
        new("CO_DOC_PHUC_LAM", "Cơ đốc Phục lâm"), new("TU_AN_HIEU_NGHIA", "Phật giáo Tứ Ân Hiếu Nghĩa"),
        new("MINH_SU_DAO", "Minh Sư đạo"), new("MINH_LY_DAO", "Minh Lý đạo – Tam Tông Miếu"),
        new("BA_LA_MON", "Bà-la-môn giáo"), new("MAC_MON", "Giáo hội Các Thánh hữu Ngày sau của Chúa Giê-su Ky-tô"),
        new("HIEU_NGHIA_TA_LON", "Phật giáo Hiếu Nghĩa Tà Lơn"), new("BUU_SON_KY_HUONG", "Bửu Sơn Kỳ Hương"),
        new("KHAC", "Khác"),
    ];

    // Mã ISO 3166-1 alpha-2.
    private static Muc[] QuocTich() =>
    [
        new("VN", "Việt Nam"), new("US", "Hoa Kỳ"), new("GB", "Vương quốc Anh"), new("FR", "Pháp"), new("DE", "Đức"),
        new("AU", "Úc"), new("JP", "Nhật Bản"), new("KR", "Hàn Quốc"), new("CN", "Trung Quốc"), new("TW", "Đài Loan"),
        new("SG", "Singapore"), new("TH", "Thái Lan"), new("PH", "Philippines"), new("IN", "Ấn Độ"), new("RU", "Nga"),
        new("KHAC", "Khác"),
    ];

    private static Muc[] TrinhDo() =>
    [
        new("THCS", "Trung học cơ sở"), new("THPT", "Trung học phổ thông"), new("SO_CAP", "Sơ cấp nghề"),
        new("TRUNG_CAP", "Trung cấp"), new("CAO_DANG", "Cao đẳng"), new("DAI_HOC", "Đại học"),
        new("THAC_SI", "Thạc sĩ"), new("TIEN_SI", "Tiến sĩ"),
    ];

    private static Muc[] QuanHe() =>
    [
        new("CON", "Con"), new("VO", "Vợ"), new("CHONG", "Chồng"), new("CHA", "Cha"), new("ME", "Mẹ"),
        new("CHA_VO_CHONG", "Cha vợ/chồng"), new("ME_VO_CHONG", "Mẹ vợ/chồng"), new("ANH_CHI_EM", "Anh/chị/em ruột"),
        new("ONG_BA", "Ông/bà"), new("CHAU", "Cháu ruột"), new("KHAC", "Khác"),
    ];

    // Mã ngân hàng theo chuẩn mã viết tắt của VietQR/NAPAS.
    private static Muc[] NganHang() =>
    [
        new("VCB", "Ngân hàng TMCP Ngoại thương Việt Nam", "Vietcombank"),
        new("BIDV", "Ngân hàng TMCP Đầu tư và Phát triển Việt Nam", "BIDV"),
        new("ICB", "Ngân hàng TMCP Công thương Việt Nam", "VietinBank"),
        new("VBA", "Ngân hàng Nông nghiệp và Phát triển Nông thôn Việt Nam", "Agribank"),
        new("TCB", "Ngân hàng TMCP Kỹ thương Việt Nam", "Techcombank"),
        new("MB", "Ngân hàng TMCP Quân đội", "MB Bank"),
        new("ACB", "Ngân hàng TMCP Á Châu", "ACB"),
        new("VPB", "Ngân hàng TMCP Việt Nam Thịnh Vượng", "VPBank"),
        new("TPB", "Ngân hàng TMCP Tiên Phong", "TPBank"),
        new("STB", "Ngân hàng TMCP Sài Gòn Thương Tín", "Sacombank"),
        new("HDB", "Ngân hàng TMCP Phát triển TP.HCM", "HDBank"),
        new("VIB", "Ngân hàng TMCP Quốc tế Việt Nam", "VIB"),
        new("SHB", "Ngân hàng TMCP Sài Gòn – Hà Nội", "SHB"),
        new("MSB", "Ngân hàng TMCP Hàng Hải Việt Nam", "MSB"),
        new("OCB", "Ngân hàng TMCP Phương Đông", "OCB"),
        new("EIB", "Ngân hàng TMCP Xuất Nhập khẩu Việt Nam", "Eximbank"),
        new("SEAB", "Ngân hàng TMCP Đông Nam Á", "SeABank"),
        new("LPB", "Ngân hàng TMCP Lộc Phát Việt Nam", "LPBank"),
    ];

    private static Muc[] LyDoNghiViec() =>
    [
        new("LUONG_THUONG", "Lương, thưởng chưa phù hợp"), new("MOI_TRUONG", "Môi trường, áp lực công việc"),
        new("CO_HOI_KHAC", "Có cơ hội việc làm khác"), new("GIA_DINH", "Lý do cá nhân, gia đình"),
        new("SUC_KHOE", "Sức khỏe"), new("HOC_TAP", "Đi học"), new("CHUYEN_NOI_O", "Chuyển nơi ở"),
        new("HET_HAN_HD", "Hết hạn hợp đồng, không tái ký"), new("KHONG_DAT_THU_VIEC", "Không đạt thử việc"),
        new("KY_LUAT", "Kỷ luật sa thải"), new("NGHI_HUU", "Nghỉ hưu"), new("KHAC", "Khác"),
    ];

    // PRD §3.5 (M2.11) – 9 nguồn.
    private static Muc[] NguonTuyenDung() =>
    [
        new("WEBSITE", "Website khách sạn"), new("TRANG_TUYEN_DUNG", "Trang tuyển dụng trực tuyến"),
        new("MANG_XA_HOI", "Mạng xã hội"), new(MaDanhMucHeThong.GioiThieuNoiBo, "Giới thiệu nội bộ"),
        new("TRUONG_DAO_TAO", "Trường đào tạo / thực tập"), new("TRUNG_TAM_VIEC_LAM", "Trung tâm dịch vụ việc làm"),
        new("CUNG_UNG_NHAN_SU", "Công ty cung ứng nhân sự"), new("TU_DEN", "Ứng viên tự đến"), new("KHAC", "Khác"),
    ];

    // PRD §3.5 (10 mục) + KHONG_DEN_NHAN_VIEC (mã hệ thống – module-2/03 §4.4).
    private static Muc[] LyDoKhongTuyen() =>
    [
        new("KHONG_DAT_CHUYEN_MON", "Không đạt chuyên môn"), new("KHONG_DAT_NGOAI_NGU", "Không đạt ngoại ngữ"),
        new("KHONG_PHU_HOP_THAI_DO", "Không phù hợp thái độ / văn hóa"), new("LUONG_KHONG_PHU_HOP", "Lương không phù hợp"),
        new("KHONG_DEN_PHONG_VAN", "Không đến phỏng vấn"), new(MaDanhMucHeThong.TuChoiDeNghi, "Từ chối đề nghị"),
        new("RUT_HO_SO", "Ứng viên rút hồ sơ"), new("KHONG_DAT_SUC_KHOE", "Không đạt sức khỏe"),
        new("DU_CHI_TIEU", "Đã đủ chỉ tiêu"), new("KHAC", "Khác"),
        new(MaDanhMucHeThong.KhongDenNhanViec, "Không đến nhận việc"),
    ];

    // §11.2 #13 – HR thêm / ngừng trên UI.
    private static Muc[] TieuChiPhongVan() =>
    [
        new("CHUYEN_MON", "Chuyên môn / tay nghề"), new("GIAO_TIEP", "Giao tiếp & thái độ phục vụ"),
        new("NGOAI_NGU", "Ngoại ngữ"), new("KINH_NGHIEM", "Kinh nghiệm"),
        new("TAC_PHONG", "Tác phong & ngoại hình"), new("VAN_HOA", "Phù hợp văn hóa khách sạn"),
    ];
}
