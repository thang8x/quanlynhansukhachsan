using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.VanBan;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Application.Services.HopDongLaoDong.InVanBan.DanhMucTruongTron;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>Thông tin lần in đưa vào nhóm <c>HeThong</c>.</summary>
public sealed record ThongTinLanIn(DateOnly NgayIn, int? LanIn, string? MaTraCuu);

/// <summary>
/// Dựng dữ liệu trộn của HĐ theo danh mục (04 §7, định dạng vi-VN – NFR-35): tiền <c>12.500.000</c>, ngày <c>05/01/2027</c>,
/// kèm biến thể <c>:chu</c>, <c>:so</c>, <c>:ngay-dai</c>. Chụp tại thời điểm in.
/// </summary>
public sealed class DuLieuTronHopDong(IAppDbContext db)
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public async Task<DuLieuTron> DungAsync(int hopDongId, int nguoiKyId, ThongTinLanIn lanIn, CancellationToken ct)
    {
        var hd = await db.HopDong.AsNoTracking()
            .Include(h => h.NhanVien).ThenInclude(n => n.QuocTich)
            .Include(h => h.NhanVien).ThenInclude(n => n.TrinhDoHocVan)
            .Include(h => h.NhanVien).ThenInclude(n => n.NganHang)
            .Include(h => h.NhanVien).ThenInclude(n => n.NoiSinhTinhThanh)
            .Include(h => h.ChucDanh).Include(h => h.BoPhan).Include(h => h.HopDongTruoc)
            .Include(h => h.PhuCap.Where(p => p.PhuLucHopDongId == null)).ThenInclude(p => p.LoaiPhuCap)
            .FirstAsync(h => h.Id == hopDongId, ct);
        var dv = await db.ThongTinDonVi.AsNoTracking().FirstOrDefaultAsync(ct) ?? new ThongTinDonVi();
        var nk = await db.NguoiKyDaiDien.AsNoTracking().FirstAsync(n => n.Id == nguoiKyId, ct);

        var t = new Dictionary<string, string?>(StringComparer.Ordinal);
        Chu(t, "DonVi.TenPhapNhan", dv.TenPhapNhan);
        Chu(t, "DonVi.TenVietTat", dv.TenVietTat);
        Chu(t, "DonVi.MaSoThue", dv.MaSoThue);
        Chu(t, "DonVi.DiaChi", dv.DiaChi);
        Chu(t, "DonVi.DienThoai", dv.DienThoai);
        Chu(t, "DonVi.Email", dv.Email);
        Chu(t, "DonVi.SoTaiKhoan", dv.SoTaiKhoan);
        Chu(t, "DonVi.NganHang", dv.NganHang);

        Chu(t, "NguoiKy.HoTen", nk.HoTen);
        Chu(t, "NguoiKy.ChucVu", nk.ChucVu);
        Chu(t, "NguoiKy.SoGiayUyQuyen", nk.SoGiayUyQuyen);
        Ngay(t, "NguoiKy.NgayUyQuyen", nk.NgayUyQuyen);
        Chu(t, "NguoiKy.CanCuDaiDien", nk.LaDaiDienPhapLuat
            ? "Người đại diện theo pháp luật"
            : $"Theo Giấy ủy quyền số {nk.SoGiayUyQuyen}" + (nk.NgayUyQuyen is { } nu ? $" ngày {nu:dd/MM/yyyy}" : ""));

        var nv = hd.NhanVien;
        Chu(t, "NLD.HoTen", nv.HoTen);
        Chu(t, "NLD.MaNV", nv.MaNhanVien);
        Chu(t, "NLD.GioiTinh", nv.GioiTinh switch { GioiTinh.Nam => "Nam", GioiTinh.Nu => "Nữ", _ => "Khác" });
        Ngay(t, "NLD.NgaySinh", nv.NgaySinh);
        Chu(t, "NLD.NoiSinh", string.Join(", ", new[] { nv.NoiSinhChiTiet, nv.NoiSinhTinhThanh?.Ten }
            .Where(x => !string.IsNullOrWhiteSpace(x))));
        Chu(t, "NLD.QuocTich", nv.QuocTich?.Ten);
        Chu(t, "NLD.SoCCCD", nv.SoCCCD);
        Ngay(t, "NLD.NgayCapCCCD", nv.NgayCapCCCD);
        Chu(t, "NLD.NoiCapCCCD", nv.NoiCapCCCD);
        Chu(t, "NLD.DiaChiThuongTru", nv.DiaChiThuongTru);
        Chu(t, "NLD.DiaChiTamTru", nv.DiaChiTamTru);
        Chu(t, "NLD.DienThoai", nv.SoDienThoai);
        Chu(t, "NLD.Email", nv.Email);
        Chu(t, "NLD.TrinhDoHocVan", nv.TrinhDoHocVan?.Ten);
        Chu(t, "NLD.MaSoBHXH", nv.MaSoBHXH);
        Chu(t, "NLD.MaSoThue", nv.MaSoThue);
        Chu(t, "NLD.SoTaiKhoan", nv.SoTaiKhoan);
        Chu(t, "NLD.NganHang", nv.NganHang?.Ten);

        var phuCap = hd.PhuCap.OrderBy(p => p.LoaiPhuCapId).ToList();
        var tongPhuCap = phuCap.Where(p => p.SoTien is not null && p.LoaiPhuCap.CachTinh == CachTinhPhuCap.TheoThang)
            .Sum(p => p.SoTien!.Value);
        Chu(t, "HD.So", hd.SoHopDong);
        Chu(t, "HD.Loai", TenLoai(hd.Loai));
        Ngay(t, "HD.NgayKy", hd.NgayKy);
        Ngay(t, "HD.NgayHieuLuc", hd.NgayHieuLuc);
        Ngay(t, "HD.NgayHetHan", hd.NgayHetHan);
        So(t, "HD.ThoiHanThang", hd.Loai != LoaiHopDong.ThuViec ? SoThang(hd.NgayHieuLuc, hd.NgayHetHan) : null);
        So(t, "HD.SoNgayThuViec", hd.Loai == LoaiHopDong.ThuViec && hd.NgayHetHan is { } kt
            ? kt.DayNumber - hd.NgayHieuLuc.DayNumber + 1 : null);
        Chu(t, "HD.ChucDanh", hd.ChucDanh.Ten);
        Chu(t, "HD.BoPhan", hd.BoPhan.Ten);
        Chu(t, "HD.NhomLaoDong", hd.NhomLaoDong == NhomLaoDong.BO ? "Khối văn phòng (BO)" : "Làm việc theo ca");
        Chu(t, "HD.DiaDiemLamViec", hd.DiaDiemLamViec);
        Chu(t, "HD.ThoiGioLamViec", hd.ThoiGioLamViec);
        Chu(t, "HD.HinhThucTraLuong", hd.HinhThucTraLuong == HinhThucTraLuong.TheoThang ? "Theo tháng" : "Theo giờ");
        Tien(t, "HD.LuongCoBan", hd.LuongCoBan);
        Tien(t, "HD.LuongHieuQua", hd.LuongHieuQua);
        Tien(t, "HD.LuongThoaThuan", hd.LuongCoBan + hd.LuongHieuQua);
        Tien(t, "HD.LuongDongBaoHiem", hd.LuongDongBaoHiem);
        Tien(t, "HD.LuongChinhThucDuKien", hd.LuongChinhThucDuKien);
        Tien(t, "HD.LuongCoBanChinhThuc", hd.LuongCoBanChinhThuc);
        Tien(t, "HD.LuongHieuQuaChinhThuc", hd.LuongHieuQuaChinhThuc);
        t["HD.TyLeLuongThuViec"] = hd.TyLeLuongThuViec?.ToString("0.##", Vi);
        Tien(t, "HD.TongPhuCap", tongPhuCap);
        Tien(t, "HD.TongThuNhap", hd.LuongCoBan + hd.LuongHieuQua + tongPhuCap);
        Chu(t, "HD.HopDongTruoc.So", hd.HopDongTruoc?.SoHopDong);

        Ngay(t, "HeThong.NgayIn", lanIn.NgayIn);
        So(t, "HeThong.LanIn", lanIn.LanIn);
        Chu(t, "HeThong.MaTraCuu", lanIn.MaTraCuu);

        var dsPhuCap = phuCap.Select((p, i) => DongPhuCap(p, i + 1)).ToList();
        return new DuLieuTron(t, new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string?>>>
        {
            [VongLapPhuCap] = dsPhuCap,
        });
    }

    private static IReadOnlyDictionary<string, string?> DongPhuCap(HopDongPhuCap p, int stt)
    {
        var l = p.LoaiPhuCap;
        var cachTinh = l.CachTinh switch
        {
            CachTinhPhuCap.TheoNgayCong => "ngày công",
            CachTinhPhuCap.TheoGio => "giờ",
            CachTinhPhuCap.TheoQuy => "quý",
            _ => "tháng",
        };
        var coSo = l.CoSoTinh switch
        {
            CoSoTinhPhuCap.LuongThoaThuan => "lương thỏa thuận",
            CoSoTinhPhuCap.LuongDongBaoHiem => "lương đóng BHXH",
            _ => "lương cơ bản",
        };
        var giaTri = p.TyLe is { } tl ? $"{tl.ToString("0.##", Vi)}% {coSo}" : $"{DinhDangTien(p.SoTien ?? 0)} đồng/{cachTinh}";
        var d = new Dictionary<string, string?>(StringComparer.Ordinal);
        void Gan(string ten, string? gt)
        {
            d[ten] = gt;
            d[$"{VongLapPhuCap}.{ten}"] = gt;
        }
        Gan("STT", stt.ToString(Vi));
        Gan("Ten", l.Ten);
        Gan("GiaTri", giaTri);
        Gan("SoTien", p.SoTien is { } st ? DinhDangTien(st) : null);
        Gan("SoTien:chu", p.SoTien is { } sc ? SoTienBangChu.Doc(sc) : null);
        Gan("TyLe", p.TyLe?.ToString("0.##", Vi));
        Gan("CachTinh", $"Theo {cachTinh}");
        return d;
    }

    public static string TenLoai(LoaiHopDong loai) => loai switch
    {
        LoaiHopDong.ThuViec => "Hợp đồng thử việc",
        LoaiHopDong.XacDinhThoiHan => "Hợp đồng lao động xác định thời hạn",
        LoaiHopDong.KhongXacDinhThoiHan => "Hợp đồng lao động không xác định thời hạn",
        _ => "Hợp đồng lao động thời vụ",
    };

    /// <summary>Số tháng tròn từ ngày hiệu lực tới hết ngày hết hạn (01/01–31/12 ⇒ 12).</summary>
    public static int? SoThang(DateOnly tu, DateOnly? den)
    {
        if (den is not { } d) return null;
        var ketThuc = d.AddDays(1);
        var m = (ketThuc.Year - tu.Year) * 12 + ketThuc.Month - tu.Month;
        return ketThuc.Day < tu.Day ? m - 1 : m;
    }

    public static string DinhDangTien(decimal x) =>
        Math.Round(x, 0, MidpointRounding.AwayFromZero).ToString("#,##0", Vi);

    private static void Chu(Dictionary<string, string?> t, string ma, string? gt) =>
        t[ma] = string.IsNullOrWhiteSpace(gt) ? null : gt.Trim();

    private static void So(Dictionary<string, string?> t, string ma, int? gt) => t[ma] = gt?.ToString(Vi);

    private static void Ngay(Dictionary<string, string?> t, string ma, DateOnly? gt)
    {
        t[ma] = gt?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        t[$"{ma}:{DinhDangNgayDai}"] = gt is { } n ? $"ngày {n:dd} tháng {n:MM} năm {n:yyyy}" : null;
    }

    private static void Tien(Dictionary<string, string?> t, string ma, decimal? gt)
    {
        t[ma] = gt is { } x ? DinhDangTien(x) : null;
        t[$"{ma}:{DinhDangChu}"] = gt is { } c ? SoTienBangChu.Doc(c) : null;
        t[$"{ma}:{DinhDangSo}"] = gt is { } s ? Math.Round(s, 0, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture) : null;
    }
}
