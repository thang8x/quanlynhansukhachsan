using HotChocolate.Authorization;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Chấm công & giải trình – đợt 5C (module-5/04 §5).</summary>
[MutationType]
public static class ChamCongMutations
{
    /// <summary>Import log từ Excel (mẫu 4 cột) – trả lịch sử import kèm lỗi theo dòng (L01..L07).</summary>
    [Authorize(Policy = DanhSachQuyen.ChamCongImport)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<LichSuImportDto> ImportLogChamCongAsync(IFile tep, IImportChamCongService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.ImportAsync(new TepChamCong(tep.Name, tep.Length ?? 0, noiDung), ct);
    }

    /// <summary>TBP / HR nhập tay giờ vào / ra (UTC) cho một ngày có ca – lý do bắt buộc.</summary>
    [Authorize(Policy = DanhSachQuyen.ChamCongSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<NgayCongDto> NhapChamCongThuCongAsync(int nhanVienId, DateOnly ngay, DateTime? gioVao, DateTime? gioRa,
        string lyDo, IChamCongService s, CancellationToken ct)
        => s.NhapThuCongAsync(new NhapChamCongLenh(nhanVienId, ngay, gioVao, gioRa, lyDo), ct);

    /// <summary>Tính lại ngày công theo bộ phận (null = toàn KS) × khoảng ≤ 31 ngày.</summary>
    [Authorize(Policy = DanhSachQuyen.ChamCongSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaTinhLaiDto> TinhLaiNgayCongAsync(int? boPhanId, DateOnly tuNgay, DateOnly denNgay,
        IChamCongService s, CancellationToken ct)
        => s.TinhLaiAsync(new TinhLaiNgayCongLenh(boPhanId, tuNgay, denNgay), ct);

    /// <summary>NV gửi giải trình cho ngày công của mình (giờ đề nghị UTC).</summary>
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonGiaiTrinhDto> GuiGiaiTrinhChamCongAsync(int ngayCongId, DateTime? gioVaoDeNghi, DateTime? gioRaDeNghi,
        string lyDo, IGiaiTrinhService s, CancellationToken ct)
        => s.GuiAsync(new GuiGiaiTrinhLenh(ngayCongId, gioVaoDeNghi, gioRaDeNghi, lyDo), ct);

    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonGiaiTrinhDto> DuyetGiaiTrinhAsync(int id, string rowVersion, string? yKien, IGiaiTrinhService s,
        CancellationToken ct)
        => s.DuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonGiaiTrinhDto> TuChoiGiaiTrinhAsync(int id, string rowVersion, string lyDo, IGiaiTrinhService s,
        CancellationToken ct)
        => s.TuChoiAsync(id, rowVersion, lyDo, ct);

    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DonGiaiTrinhDto> HuyGiaiTrinhAsync(int id, string rowVersion, IGiaiTrinhService s, CancellationToken ct)
        => s.HuyAsync(id, rowVersion, ct);
}
