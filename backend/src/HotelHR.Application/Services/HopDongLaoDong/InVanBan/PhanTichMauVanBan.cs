using System.Security.Cryptography;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.VanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>Kết quả đối chiếu thẻ của mẫu với danh mục (lưu JSON trong <c>MauVanBanPhienBan.DanhSachTruong</c>).</summary>
public sealed record DanhSachTruongMau(IReadOnlyList<string> HopLe, IReadOnlyList<string> KhongNhanDien)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public string ToJson() => JsonSerializer.Serialize(this, Json);

    public static DanhSachTruongMau Doc(string json) =>
        JsonSerializer.Deserialize<DanhSachTruongMau>(json, Json) ?? new DanhSachTruongMau([], []);
}

/// <summary>Kiểm tra tệp mẫu khi tải (FR-MAU-01, 02): đuôi .docx, dung lượng, cấu trúc thẻ, trường lạ; lưu tệp đã chuẩn hóa.</summary>
public sealed class PhanTichMauVanBan(ITronVanBan tron, ILuuTruTep luuTru, IThamSoService thamSo)
{
    public const string ThuMuc = "mau-van-ban";
    private const long BytePerMB = 1024 * 1024;

    /// <summary>Tạo phiên bản (chưa Add vào DB) với tệp đã ghi ra kho; người gọi xóa tệp nếu lưu DB lỗi.</summary>
    public async Task<(MauVanBanPhienBan PhienBan, DanhSachTruongMau Truong)> TaoPhienBanAsync(
        LoaiVanBan loai, int soPhienBan, TepTaiLen tep, string? ghiChu, CancellationToken ct)
    {
        var tenFile = KiemTra.BatBuoc(Path.GetFileName(tep.TenFile), "tên tệp", 255);
        if (!string.Equals(Path.GetExtension(tenFile), ".docx", StringComparison.OrdinalIgnoreCase))
            throw new LoiNghiepVuException(MaLoiHopDong.MauKhongPhaiDocx, "Mẫu phải là tệp Word .docx.");
        var gioiHan = await thamSo.LaySoNguyenAsync(MaThamSo.TepDungLuongMB, ct: ct) * BytePerMB;
        if (tep.KichThuoc <= 0 || tep.KichThuoc > gioiHan)
            throw new LoiNghiepVuException(MaLoiHopDong.TepVuotDungLuong, "Tệp vượt dung lượng cho phép.");

        using var ms = new MemoryStream();
        await tep.NoiDung.CopyToAsync(ms, ct);
        if (ms.Length > gioiHan)
            throw new LoiNghiepVuException(MaLoiHopDong.TepVuotDungLuong, "Tệp vượt dung lượng cho phép.");

        var kq = tron.PhanTich(ms.ToArray());
        var truong = DoiChieu(loai, kq.The);
        var duongDan = await luuTru.LuuAsync(ThuMuc, tenFile, new MemoryStream(kq.NoiDung), ct);
        return (new MauVanBanPhienBan
        {
            PhienBan = soPhienBan, TenFile = tenFile, DuongDan = duongDan, KichThuoc = kq.NoiDung.LongLength,
            BamSha256 = Bam(kq.NoiDung), DanhSachTruong = truong.ToJson(),
            GhiChuThayDoi = KiemTra.TuyChon(ghiChu, "ghi chú thay đổi", 1000),
        }, truong);
    }

    public static string Bam(byte[] noiDung) => Convert.ToHexStringLower(SHA256.HashData(noiDung));

    /// <summary>
    /// Đối chiếu thẻ với danh mục: trường đơn (kèm bộ định dạng hợp lệ), thẻ lặp <c>#Ten</c>, điều kiện <c>?Truong</c>;
    /// trong vòng lặp nhận cả <c>Ten</c> lẫn <c>PhuCap.Ten</c>. Không khớp ⇒ trường không nhận diện (W6003, không chặn).
    /// </summary>
    public static DanhSachTruongMau DoiChieu(LoaiVanBan loai, IReadOnlyList<TheTron> dsThe)
    {
        var danhMuc = DanhMucTruongTron.Theo(loai);
        var vongLap = DanhMucTruongTron.DsVongLap(loai);
        var hopLe = new SortedSet<string>(StringComparer.Ordinal);
        var la = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var the in dsThe)
        {
            var ma = NhanDien(the, danhMuc, vongLap);
            if (ma is null) la.Add(the.Ten);
            else hopLe.Add(ma);
        }
        return new DanhSachTruongMau([.. hopLe], [.. la]);
    }

    private static string? NhanDien(TheTron the, IReadOnlyList<TruongTronDto> danhMuc, IReadOnlySet<string> vongLap)
    {
        if (the.Ten.StartsWith('#')) return vongLap.Contains(the.Ten[1..]) ? the.Ten : null;
        if (the.Ten.StartsWith('?'))
            return danhMuc.Any(t => t.VongLap is null && t.Ma == the.Ten[1..]) ? the.Ten : null;

        var hai = the.Ten.IndexOf(':', StringComparison.Ordinal);
        var goc = hai < 0 ? the.Ten : the.Ten[..hai];
        var dinhDang = hai < 0 ? null : the.Ten[(hai + 1)..];
        var t = danhMuc.FirstOrDefault(x => x.VongLap is null && x.Ma == goc)
            ?? (the.VongLap is { } vl
                ? danhMuc.FirstOrDefault(x => x.VongLap == vl && (x.Ma == goc || x.Ma == $"{vl}.{goc}"))
                : null);
        if (t is null || (dinhDang is not null && !t.DinhDangHoTro.Contains(dinhDang))) return null;
        return t.Ma;
    }

    /// <summary>Trường bắt buộc có mặt trong mẫu (Q-IN-01: chỉ bắt trường mẫu dùng tới).</summary>
    public static IReadOnlyList<string> TruongBatBuoc(LoaiVanBan loai, DanhSachTruongMau truong) =>
        [.. DanhMucTruongTron.Theo(loai).Where(t => t.BatBuoc && truong.HopLe.Contains(t.Ma)).Select(t => t.Ma)];
}
