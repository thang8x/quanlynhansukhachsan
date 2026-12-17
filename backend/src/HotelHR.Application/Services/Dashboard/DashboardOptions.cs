namespace HotelHR.Application.Services.Dashboard;

public sealed class DashboardOptions
{
    public const string Section = "Dashboard";

    /// <summary>Số ngày trước hạn bắt đầu cảnh báo HĐ/chứng chỉ (PRD §3.4, §4.4).</summary>
    public int SoNgayCanhBaoHetHan { get; set; } = 30;

    /// <summary>Số mục tối đa mỗi danh sách trên Dashboard (phần còn lại xem ở trang chi tiết).</summary>
    public int SoMucToiDa { get; set; } = 10;
}
