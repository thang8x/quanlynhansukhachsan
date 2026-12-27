using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

// ── Ca (module-5/04 §1, §3) ──

public sealed record DoanGioDto(int ThuTu, TimeOnly GioBatDau, TimeOnly GioKetThuc, bool QuaNuaDem);

public sealed record CaDto(
    int Id, string Ma, string Ten, int? BoPhanId, string? TenBoPhan, bool LaCaNghi, decimal SoCongQuyDoi,
    int PhutNghiGiuaCa, bool NghiGiuaCaTinhCong, int DungSaiDiMuonPhut, int DungSaiVeSomPhut, string? MauHienThi,
    bool DangHoatDong, IReadOnlyList<DoanGioDto> DoanGio, decimal GioChuan, decimal GioDemChuan, bool DaSuDung,
    string RowVersion, bool LaCaHanhChinh = false)
{
    public static CaDto Tu(Ca x, string? tenBoPhan, bool daSuDung, TimeOnly demTu, TimeOnly demDen)
    {
        var du = DuLieu(x);
        var doan = x.DoanGio.Where(d => !d.DaXoa).OrderBy(d => d.ThuTu)
            .Select(d => new DoanGioDto(d.ThuTu, d.GioBatDau, d.GioKetThuc, d.GioKetThuc <= d.GioBatDau)).ToList();
        return new CaDto(x.Id, x.Ma, x.Ten, x.BoPhanId, tenBoPhan, x.LaCaNghi, x.SoCongQuyDoi, x.PhutNghiGiuaCa,
            x.NghiGiuaCaTinhCong, x.DungSaiDiMuonPhut, x.DungSaiVeSomPhut, x.MauHienThi, x.DangHoatDong, doan,
            GioCa.GioChuan(du), GioCa.GioDem(du, demTu, demDen), daSuDung, DongThoi.MaHoa(x.RowVersion), x.LaCaHanhChinh);
    }

    public static CaDuLieu DuLieu(Ca x) => new(x.LaCaNghi,
        [.. x.DoanGio.Where(d => !d.DaXoa).Select(d => new DoanGioCa(d.ThuTu, d.GioBatDau, d.GioKetThuc))],
        x.PhutNghiGiuaCa, x.NghiGiuaCaTinhCong, x.SoCongQuyDoi);
}

/// <summary>Kết quả ghi ca kèm cảnh báo (W8001, W8009).</summary>
public sealed record KetQuaCaDto(CaDto Ca, IReadOnlyList<string> CanhBao);

public sealed record DoanGioLenh(TimeOnly GioBatDau, TimeOnly GioKetThuc);

public sealed record ThongTinCaLenh(
    string Ten, int? BoPhanId, bool LaCaNghi, decimal SoCongQuyDoi, IReadOnlyList<DoanGioLenh> DoanGio,
    int PhutNghiGiuaCa, bool NghiGiuaCaTinhCong, int DungSaiDiMuonPhut, int DungSaiVeSomPhut, string? MauHienThi, bool LaCaHanhChinh = false);

/// <summary>Ca rút gọn dùng trong mẫu xoay vòng, định biên.</summary>
public sealed record CaTomTatDto(int Id, string Ma, string Ten, bool LaCaNghi, string? MauHienThi, bool LaCaHanhChinh = false)
{
    public static CaTomTatDto Tu(Ca x) => new(x.Id, x.Ma, x.Ten, x.LaCaNghi, x.MauHienThi, x.LaCaHanhChinh);
}

// ── Mẫu xoay vòng ──

public sealed record NgayMauDto(int NgayThu, CaTomTatDto Ca);

public sealed record MauXoayVongDto(
    int Id, string Ma, string Ten, int? BoPhanId, string? TenBoPhan, int SoNgayChuKy, string? MoTa,
    IReadOnlyList<NgayMauDto> ChiTiet, int SoKipDung, string RowVersion);

public sealed record KetQuaMauXoayVongDto(MauXoayVongDto Mau, IReadOnlyList<string> CanhBao);

public sealed record NgayMauLenh(int NgayThu, int CaId);

public sealed record ThongTinMauLenh(string Ten, int SoNgayChuKy, IReadOnlyList<NgayMauLenh> ChiTiet, string? MoTa);

// ── Kíp ──

public sealed record KipDto(
    int Id, string Ma, string Ten, int BoPhanId, string TenBoPhan, int MauXoayVongId, string MaMau, string TenMau,
    int SoNgayChuKy, DateOnly NgayBatDauChuKy, IReadOnlyList<NhanVienTomTatDto> NhanVien, string RowVersion);

public sealed record ThongTinKipLenh(string Ten, int MauXoayVongId, DateOnly NgayBatDauChuKy);

// ── Định biên ──

public sealed record DinhBienDto(
    int Id, int BoPhanId, CaTomTatDto Ca, LoaiNgay LoaiNgay, int SoNguoiToiThieu, string RowVersion, int? MuaKinhDoanhId = null);

public sealed record DongDinhBienLenh(int CaId, LoaiNgay LoaiNgay, int SoNguoiToiThieu);

/// <summary>Một ngày × ca thiếu định biên (module-5/04 §1 <c>DinhBienNgay</c>).</summary>
public sealed record DinhBienNgayDto(DateOnly Ngay, int CaId, int SoNguoi, int ToiThieu);
