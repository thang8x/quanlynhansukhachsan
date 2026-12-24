namespace HotelHR.Application.Services.NghiPhep;

/// <summary>Mã lỗi / cảnh báo Module 4 (module-4/04 §8). FE ánh xạ sang E7xxx / W7xxx trong <c>maThongBao.ts</c> – không đổi mã cũ.</summary>
public static class MaLoiNghiPhep
{
    public const string KhongTimThay = "KHONG_TIM_THAY";
    public const string KhongDuQuyen = "KHONG_DU_QUYEN";

    /// <summary>E7001 – trùng mã loại nghỉ.</summary>
    public const string LoaiNghiDaTonTai = "LOAI_NGHI_DA_TON_TAI";
    /// <summary>E7005 – có ngày thuộc kỳ đã chốt / khóa.</summary>
    public const string KyDonTuDaChot = "KY_DON_TU_DA_CHOT";
    /// <summary>E7019 – trùng ngày lễ.</summary>
    public const string NgayLeDaTonTai = "NGAY_LE_DA_TON_TAI";

    /// <summary>W7008 – ngày lễ theo luật trùng T7 / CN (gợi ý ngày nghỉ bù lễ).</summary>
    public const string CanhBaoLeTrungNghiTuan = "W7008";
}
