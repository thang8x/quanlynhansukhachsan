namespace HotelHR.Domain.Enums;

/// <summary>Trình độ yêu cầu của chức danh – quyết định thời hạn thử việc tối đa 60/30/6 ngày (PRD §4.1).</summary>
public enum TrinhDoYeuCau
{
    CaoDangTroLen = 1,
    TrungCap = 2,
    PhoThong = 3,
}
