using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Phạm vi lịch (<c>LICH.XEM</c> / <c>LICH.QUAN_LY</c>) và giới hạn khoảng ngày (module-5/03 §6, 04 §2.2).</summary>
public sealed class PhamViLich(IPhamViDuLieuService phamVi, IThamSoService thamSo)
{
    public Task<IReadOnlySet<int>?> BoPhanAsync(string maQuyen, CancellationToken ct) =>
        phamVi.LayBoPhanTrongPhamViAsync(maQuyen, ct);

    public PhamViDuLieu? PhamVi(string maQuyen) => phamVi.PhamVi(maQuyen);

    public bool LaToanKs(string maQuyen) => phamVi.PhamVi(maQuyen) == PhamViDuLieu.ToanKhachSan;

    /// <summary>Bộ phận ngoài phạm vi ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    public async Task DamBaoBoPhanAsync(int boPhanId, string maQuyen, CancellationToken ct)
    {
        if (!await CoBoPhanAsync(boPhanId, maQuyen, ct))
            throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task<bool> CoBoPhanAsync(int boPhanId, string maQuyen, CancellationToken ct) =>
        await phamVi.LayBoPhanTrongPhamViAsync(maQuyen, ct) is not { } ds || ds.Contains(boPhanId);

    /// <summary>[tu, den] hợp lệ và không dài hơn <c>LICH_SINH_TOI_DA_NGAY</c> ⇒ E8010.</summary>
    public async Task DamBaoKhoangAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct)
    {
        var toiDa = await thamSo.LaySoNguyenAsync(MaThamSo.LichSinhToiDaNgay, ct: ct);
        if (denNgay < tuNgay || denNgay.DayNumber - tuNgay.DayNumber + 1 > toiDa)
            throw new LoiNghiepVuException(MaLoiCaLich.KhoangNgayQuaDai, $"Khoảng ngày tối đa {toiDa} ngày.", [$"{toiDa}"]);
    }

    public const string Xem = DanhSachQuyen.LichXem;
    public const string QuanLy = DanhSachQuyen.LichQuanLy;
}
