using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Common;

/// <summary>
/// Thời gian thử việc tối đa theo trình độ yêu cầu của chức danh – Bộ luật Lao động 2019 Điều 25 (PRD §4.1):
/// cao đẳng trở lên 60 ngày · trung cấp, công nhân kỹ thuật 30 ngày · công việc khác 6 ngày làm việc.
/// Là quy định luật (không phải tham số vận hành) – đổi khi luật đổi.
/// </summary>
public static class ThoiHanThuViec
{
    public static int SoNgayToiDa(TrinhDoYeuCau trinhDo) => trinhDo switch
    {
        TrinhDoYeuCau.CaoDangTroLen => 60,
        TrinhDoYeuCau.TrungCap => 30,
        TrinhDoYeuCau.PhoThong => 6,
        _ => throw new ArgumentOutOfRangeException(nameof(trinhDo), trinhDo, null),
    };
}
