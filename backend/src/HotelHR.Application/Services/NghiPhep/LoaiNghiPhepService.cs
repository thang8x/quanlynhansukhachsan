using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep;

/// <summary>Danh mục loại nghỉ (FR-NP-01, module-4/04 §3). Không xóa – chỉ ngừng; mã và nhóm bất biến.</summary>
public interface ILoaiNghiPhepService
{
    Task<IReadOnlyList<LoaiNghiPhepDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default);
    Task<LoaiNghiPhepDto> TaoAsync(string ma, LoaiNghi nhom, ThongTinLoaiNghiLenh lenh, CancellationToken ct = default);
    Task<LoaiNghiPhepDto> CapNhatAsync(int id, string rowVersion, ThongTinLoaiNghiLenh lenh, CancellationToken ct = default);
    Task<LoaiNghiPhepDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangSuDung, CancellationToken ct = default);
}

public sealed partial class LoaiNghiPhepService(IAppDbContext db) : ILoaiNghiPhepService
{
    public const int DoDaiTen = 100;

    [GeneratedRegex("^[A-Z0-9_]{2,30}$")]
    private static partial Regex MaHopLe();

    public async Task<IReadOnlyList<LoaiNghiPhepDto>> DanhSachAsync(bool baoGomNgung, CancellationToken ct = default)
    {
        var q = db.LoaiNghiPhep.AsNoTracking();
        if (!baoGomNgung) q = q.Where(x => x.DangSuDung);
        var ds = await q.OrderBy(x => x.ThuTu).ThenBy(x => x.Ma).ToListAsync(ct);
        var daDung = (await db.DonNghiPhep.AsNoTracking().Where(d => d.LoaiNghiPhepId != null)
            .Select(d => d.LoaiNghiPhepId!.Value).Distinct().ToListAsync(ct)).ToHashSet();
        return [.. ds.Select(x => LoaiNghiPhepDto.Tu(x, daDung.Contains(x.Id)))];
    }

    public async Task<LoaiNghiPhepDto> TaoAsync(string ma, LoaiNghi nhom, ThongTinLoaiNghiLenh lenh,
        CancellationToken ct = default)
    {
        var maChuan = (ma ?? "").Trim().ToUpperInvariant();
        if (!MaHopLe().IsMatch(maChuan))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã loại nghỉ gồm 2–30 ký tự chữ in hoa, số hoặc gạch dưới.");
        if (!Enum.IsDefined(nhom))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Nhóm loại nghỉ không hợp lệ.");
        if (await db.LoaiNghiPhep.AnyAsync(x => x.Ma == maChuan, ct)) throw LoiTrungMa();

        var x = new LoaiNghiPhep { Ma = maChuan, Ten = "", Nhom = nhom };
        Gan(x, lenh);
        db.LoaiNghiPhep.Add(x);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
        return LoaiNghiPhepDto.Tu(x);
    }

    public async Task<LoaiNghiPhepDto> CapNhatAsync(int id, string rowVersion, ThongTinLoaiNghiLenh lenh,
        CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        Gan(x, lenh);
        await db.LuuCoKiemTraAsync(ct);
        return LoaiNghiPhepDto.Tu(x);
    }

    public async Task<LoaiNghiPhepDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangSuDung,
        CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        db.KiemTra(x, rowVersion);
        x.DangSuDung = dangSuDung;
        await db.LuuCoKiemTraAsync(ct);
        return LoaiNghiPhepDto.Tu(x);
    }

    /// <summary>Kiểm tra theo CHECK của bảng (module-4/03 §3.1) để trả lỗi nghiệp vụ thay vì lỗi CSDL.</summary>
    private static void Gan(LoaiNghiPhep x, ThongTinLoaiNghiLenh lenh)
    {
        if (!Enum.IsDefined(lenh.TraLuong) || !Enum.IsDefined(lenh.DonViToiThieu) || !Enum.IsDefined(lenh.CachDemNgay)
            || lenh.QuyTru is { } q && !Enum.IsDefined(q))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Giá trị lựa chọn không hợp lệ.");
        if (lenh.QuyTru is not null && x.Nhom is not (LoaiNghi.PhepNam or LoaiNghi.NghiBu))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Chỉ nhóm phép năm / nghỉ bù được trừ quỹ.");
        if (lenh.QuyTru == LoaiQuyNghi.PhepNam && x.Nhom != LoaiNghi.PhepNam
            || lenh.QuyTru == LoaiQuyNghi.NghiBu && x.Nhom != LoaiNghi.NghiBu)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Quỹ trừ phải khớp nhóm loại nghỉ.");
        if (lenh.DonViToiThieu == DonViNghi.Gio && lenh.QuyTru != LoaiQuyNghi.NghiBu)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Đơn vị giờ chỉ dùng cho loại trừ quỹ nghỉ bù.");
        if (lenh.GioiHanNgay is <= 0 or > 999 || lenh.NguongCap2Ngay is <= 0 or > 999)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Giới hạn và ngưỡng cấp 2 phải lớn hơn 0.");
        if (lenh.GioiHanNgay is { } gh && gh * 2 != decimal.Truncate(gh * 2)
            || lenh.NguongCap2Ngay is { } ng && ng * 2 != decimal.Truncate(ng * 2))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Số ngày làm tròn đến 0,5.");
        if (lenh.ThuTu < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Thứ tự không được âm.");

        x.Ten = KiemTra.BatBuoc(lenh.Ten, "tên loại nghỉ", DoDaiTen);
        x.TraLuong = lenh.TraLuong;
        x.QuyTru = lenh.QuyTru;
        x.DonViToiThieu = lenh.DonViToiThieu;
        x.GioiHanNgay = lenh.GioiHanNgay;
        x.CachDemNgay = lenh.CachDemNgay;
        x.CanGiayTo = lenh.CanGiayTo;
        x.NguongCap2Ngay = lenh.NguongCap2Ngay;
        x.ThuTu = lenh.ThuTu;
    }

    private async Task<LoaiNghiPhep> TimAsync(int id, CancellationToken ct) =>
        await db.LoaiNghiPhep.FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Loại nghỉ không tồn tại.");

    private static LoiNghiepVuException LoiTrungMa() =>
        new(MaLoiNghiPhep.LoaiNghiDaTonTai, "Mã loại nghỉ đã tồn tại.");
}
