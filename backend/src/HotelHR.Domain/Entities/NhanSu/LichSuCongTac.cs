using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>
/// Lịch sử công tác: mọi thay đổi bộ phận/chức danh/cấp bậc/nhóm lao động kèm ngày hiệu lực (PRD §3.3, §3.4).
/// Tính lương tách đoạn ngày khi đổi nhóm lao động giữa tháng dựa trên bảng này.
/// </summary>
public class LichSuCongTac : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public LoaiThayDoiCongTac LoaiThayDoi { get; set; }
    public DateOnly NgayHieuLuc { get; set; }
    /// <summary>Quyết định nhân sự làm phát sinh thay đổi (PRD §3.6).</summary>
    public int? QuyetDinhId { get; set; }
    public QuyetDinhNhanSu? QuyetDinh { get; set; }

    public int? BoPhanCuId { get; set; }
    public BoPhan? BoPhanCu { get; set; }
    public int? BoPhanMoiId { get; set; }
    public BoPhan? BoPhanMoi { get; set; }

    public int? ChucDanhCuId { get; set; }
    public ChucDanh? ChucDanhCu { get; set; }
    public int? ChucDanhMoiId { get; set; }
    public ChucDanh? ChucDanhMoi { get; set; }

    public int? CapBacCuId { get; set; }
    public CapBac? CapBacCu { get; set; }
    public int? CapBacMoiId { get; set; }
    public CapBac? CapBacMoi { get; set; }

    public NhomLaoDong? NhomLaoDongCu { get; set; }
    public NhomLaoDong? NhomLaoDongMoi { get; set; }

    public string? GhiChu { get; set; }
}
