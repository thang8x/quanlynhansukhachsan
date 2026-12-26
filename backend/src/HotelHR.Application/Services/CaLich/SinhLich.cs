using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Kíp dùng cho sinh lịch: pha chu kỳ + ca của từng ngày 1..N (chỉ số 0 = ngày 1).</summary>
public sealed record KipSinhLich(int KipId, DateOnly NgayBatDauChuKy, IReadOnlyList<int> CaTheoNgay);

/// <summary>Dòng lịch hiện có của một ô NV × ngày (null = chưa có dòng).</summary>
public sealed record DongLichHienCo(int Id, TrangThaiLich TrangThai, NguonLich Nguon, int CaId);

public enum HanhDongSinh
{
    Them = 1,
    CapNhat = 2,
    BoQua = 3,
}

/// <summary>Hàm thuần sinh lịch theo mẫu xoay vòng (module-5/02 §3.2).</summary>
public static class SinhLich
{
    /// <summary>Ngày thứ (1..N) của <paramref name="ngay"/> trong chu kỳ bắt đầu <paramref name="batDau"/> – mod không âm.</summary>
    public static int NgayThu(DateOnly ngay, DateOnly batDau, int soNgayChuKy)
    {
        if (soNgayChuKy < 1) throw new ArgumentOutOfRangeException(nameof(soNgayChuKy));
        var lech = ngay.DayNumber - batDau.DayNumber;
        return ((lech % soNgayChuKy) + soNgayChuKy) % soNgayChuKy + 1;
    }

    /// <summary>Ca của kíp ở ngày <paramref name="ngay"/>.</summary>
    public static int CaCuaNgay(KipSinhLich kip, DateOnly ngay) =>
        kip.CaTheoNgay[NgayThu(ngay, kip.NgayBatDauChuKy, kip.CaTheoNgay.Count) - 1];

    /// <summary>
    /// Quyết định cho một ô: chưa có ⇒ thêm; đã công bố / khóa ⇒ bỏ qua; nháp phân tay chỉ ghi đè khi <paramref name="ghiDeNhap"/>;
    /// nháp khác ⇒ cập nhật (trùng ca ⇒ bỏ qua).
    /// </summary>
    public static HanhDongSinh QuyetDinh(DongLichHienCo? dong, int caMoi, bool ghiDeNhap)
    {
        if (dong is null) return HanhDongSinh.Them;
        if (dong.TrangThai != TrangThaiLich.Nhap) return HanhDongSinh.BoQua;
        if (dong.Nguon == NguonLich.PhanTay && !ghiDeNhap) return HanhDongSinh.BoQua;
        return dong.CaId == caMoi && dong.Nguon == NguonLich.MauXoayVong ? HanhDongSinh.BoQua : HanhDongSinh.CapNhat;
    }

    /// <summary>Khoảng ngày NV thuộc nhân sự giao với [tu, den]; null nếu không giao.</summary>
    public static (DateOnly Tu, DateOnly Den)? KhoangLamViec(DateOnly tu, DateOnly den, DateOnly vaoLam, DateOnly? nghiViec)
    {
        var a = tu > vaoLam ? tu : vaoLam;
        var b = nghiViec is DateOnly n && n < den ? n : den;
        return a <= b ? (a, b) : null;
    }
}
