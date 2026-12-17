using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Nhiệm kỳ giữ chức vụ (PRD §3.6). DenNgay null = đang giữ; miễn nhiệm thì đóng nhiệm kỳ.</summary>
public class BoNhiemChucVu : BaseEntity
{
    public int NhanVienId { get; set; }
    public NhanVien NhanVien { get; set; } = null!;

    public int ChucVuId { get; set; }
    public ChucVu ChucVu { get; set; } = null!;

    public int BoPhanId { get; set; }
    public BoPhan BoPhan { get; set; } = null!;

    public DateOnly TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    /// <summary>Kiêm nhiệm – không tính là chức vụ chính.</summary>
    public bool LaKiemNhiem { get; set; }

    public int QuyetDinhBoNhiemId { get; set; }
    public QuyetDinhNhanSu QuyetDinhBoNhiem { get; set; } = null!;
    public int? QuyetDinhMienNhiemId { get; set; }
    public QuyetDinhNhanSu? QuyetDinhMienNhiem { get; set; }
}
