using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.DinhBienMua;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Định biên theo mùa / tự động – đợt 5F.1 (API-DB-02/04/05/09). Toàn KS / bộ phận kiểm trong service.</summary>
[MutationType]
public static class DinhBienMuaMutations
{
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MuaKinhDoanhDto> TaoMuaKinhDoanhAsync(string ma, string ten, DateOnly tuNgay, DateOnly denNgay, int uuTien,
        bool lapHangNam, string? mauHienThi, IMuaKinhDoanhService s, CancellationToken ct)
        => s.TaoAsync(new ThongTinMuaLenh(ma, ten, tuNgay, denNgay, uuTien, lapHangNam, mauHienThi), ct);

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MuaKinhDoanhDto> CapNhatMuaKinhDoanhAsync(int id, string rowVersion, string ma, string ten, DateOnly tuNgay,
        DateOnly denNgay, int uuTien, bool lapHangNam, string? mauHienThi, IMuaKinhDoanhService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinMuaLenh(ma, ten, tuNgay, denNgay, uuTien, lapHangNam, mauHienThi), ct);

    /// <summary>Ngừng mùa (<c>moLai = true</c> ⇒ dùng lại, kiểm chồng ngày E8060).</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MuaKinhDoanhDto> NgungMuaKinhDoanhAsync(int id, string rowVersion, IMuaKinhDoanhService s, CancellationToken ct,
        bool moLai = false)
        => s.DoiTrangThaiAsync(id, rowVersion, moLai, ct);

    /// <summary>Ghi theo lô (ngày × loại); trả số dòng đã ghi.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> LuuKeHoachCongSuatAsync(IReadOnlyList<DongKeHoachLenh> dong, IKeHoachCongSuatService s, CancellationToken ct)
        => s.LuuAsync(dong, ct);

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaImportKeHoachDto> ImportKeHoachCongSuatAsync(IFile tep, IKeHoachCongSuatService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.ImportAsync(new TepChamCong(tep.Name, tep.Length ?? 0, noiDung), ct);
    }

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DinhMucNangSuatDto> LuuDinhMucNangSuatAsync(int boPhanId, ChiSoDan chiSoDan, decimal nangSuatMoiNguoiCa,
        DateOnly hieuLucTu, string? ghiChu, IReadOnlyList<DinhMucCaLenh> ca, IDinhMucNangSuatService s, CancellationToken ct)
        => s.LuuAsync(new LuuDinhMucLenh(boPhanId, chiSoDan, nangSuatMoiNguoiCa, hieuLucTu, ghiChu, ca), ct);

    /// <summary>HR duyệt (toàn KS – Q-M5-43): chỉ ghi các ô gửi lên + nhật ký.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<IReadOnlyList<DinhBienDto>> ApDungDeXuatDinhBienAsync(int boPhanId, int? muaKinhDoanhId,
        IReadOnlyList<DongApDungLenh> dong, IDeXuatDinhBienService s, CancellationToken ct)
        => s.ApDungAsync(boPhanId, muaKinhDoanhId, dong, ct);
}
