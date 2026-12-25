using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Chuyển lô phiếu sang DTO kèm thao tác người xem được làm (nạp ngữ cảnh quyền một lần).</summary>
public sealed class ChuyenDoiPhieuOT(QuyenDonNghi quyen, TinhPhieuOT tinh)
{
    public async Task<IReadOnlyList<PhieuOTDto>> SangDtoAsync(IReadOnlyList<PhieuOT> ds, CancellationToken ct)
    {
        var tt = ds.ToDictionary(p => p.Id, ThongTin);
        var bc = await quyen.TaiAsync([.. tt.Values], ct);
        return [.. ds.Select(p => PhieuOTAnhXa.SangDto(p, PhieuOTAnhXa.Tinh(bc, tt[p.Id], p.DaXacNhanGio, p.HinhThucBu == HinhThucBuOT.TraTien)))];
    }

    public async Task<PhieuOTDto> SangDtoAsync(PhieuOT p, CancellationToken ct) => (await SangDtoAsync([p], ct))[0];

    public DonThongTin ThongTin(PhieuOT p) =>
        PhieuOTAnhXa.ThongTin(p, DateOnly.FromDateTime(tinh.SangDiaPhuong(p.ThoiDiemKetThuc).AddTicks(-1)));
}
