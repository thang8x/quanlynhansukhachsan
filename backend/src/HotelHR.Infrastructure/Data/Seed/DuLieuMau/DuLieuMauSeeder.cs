using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// B3F.1 – dữ liệu mẫu demo / E2E (analyze/khai-quat-chuc-nang-dot-3f §3). Chỉ chạy khi bật <c>Seed:DuLieuMau</c> và
/// không ở Production. Idempotent: đã có NV mã <c>DEMO..</c> ⇒ bỏ qua phần nhân sự; không sửa bản ghi không phải mẫu.
/// Ghi entity ở trạng thái cuối (không qua quy trình) ⇒ không sinh biến động BH (Q-3F-08).
/// </summary>
public sealed class DuLieuMauSeeder(
    AppDbContext db, MauVanBanMauSeeder mauVanBan, NghiPhepMauSeeder nghiPhep, CaLichMauSeeder caLich, LuongMauSeeder luong,
    TimeProvider time, ILogger<DuLieuMauSeeder> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        await ThongTinDonViAsync(ct);
        await NguoiKyAsync(ct);
        await NhanSuAsync(ct);
        await mauVanBan.SeedAsync(ct);
        await nghiPhep.SeedAsync(ct);
        await caLich.SeedAsync(ct);
        await luong.SeedAsync(ct);
    }

    /// <summary>Điền thông tin đơn vị khi còn trống (để in được HĐ); không đè thông tin HR đã nhập.</summary>
    private async Task ThongTinDonViAsync(CancellationToken ct)
    {
        var dv = await db.ThongTinDonVi.FirstOrDefaultAsync(x => x.Id == ThongTinDonVi.IdDuyNhat, ct);
        if (dv is null || !string.IsNullOrWhiteSpace(dv.TenPhapNhan)) return;
        dv.TenPhapNhan = "Công ty TNHH Khách sạn Mẫu (DEMO)";
        dv.TenVietTat = "KS DEMO";
        dv.MaSoThue = "0100000000";
        dv.DiaChi = "01 Đường Mẫu, Quận Hoàn Kiếm, Hà Nội";
        dv.DienThoai = "0240000000";
        dv.DiaDiemLamViecMacDinh ??= "Khách sạn Mẫu – 01 Đường Mẫu, Hà Nội";
        await db.SaveChangesAsync(ct);
    }

    /// <summary>GM mặc định + Phó GM ủy quyền – chỉ khi chưa có người ký nào.</summary>
    private async Task NguoiKyAsync(CancellationToken ct)
    {
        if (await db.NguoiKyDaiDien.AnyAsync(ct)) return;
        var tu = time.HomNay().AddYears(-1);
        db.NguoiKyDaiDien.AddRange(
            new NguoiKyDaiDien { HoTen = "Đặng Văn Tổng Quản Lý", ChucVu = "Tổng Giám đốc", LaDaiDienPhapLuat = true, HieuLucTu = tu, LaMacDinh = true },
            new NguoiKyDaiDien
            {
                HoTen = "Ngô Thị Phó Quản Lý", ChucVu = "Phó Tổng Giám đốc", SoGiayUyQuyen = "01/UQ-DEMO", NgayUyQuyen = tu, HieuLucTu = tu,
            });
        await db.SaveChangesAsync(ct);
    }

    private async Task NhanSuAsync(CancellationToken ct)
    {
        if (await db.NhanVien.IgnoreQueryFilters().AnyAsync(n => n.MaNhanVien.StartsWith(KichBanDuLieuMau.TienTo), ct)) return;

        var homNay = time.HomNay();
        var boPhan = await db.BoPhan.AsNoTracking().ToDictionaryAsync(b => b.Ma, b => b.Id, ct);
        var chucDanh = await db.ChucDanh.AsNoTracking().ToDictionaryAsync(c => c.Ma, c => c.Id, ct);
        var phuCap = await db.LoaiPhuCap.AsNoTracking().ToDictionaryAsync(l => l.Ma, l => l.Id, ct);
        var lienKet = new List<(string TaiKhoan, NhanVien Nv)>();

        await db.TrongTransactionAsync(async c =>
        {
            foreach (var m in KichBanDuLieuMau.DanhSach())
            {
                var nv = TaoNhanVien(m, boPhan[m.MaBoPhan], chucDanh[m.MaChucDanh], homNay);
                HopDong? truoc = null;
                var stt = 0;
                foreach (var h in m.HopDong)
                {
                    var hd = TaoHopDong(nv, h, ++stt, homNay, phuCap["AN_CA"]);
                    if (h.NoiTiepHopDongTruoc) hd.HopDongTruoc = truoc;
                    nv.HopDong.Add(hd);
                    truoc = hd;
                }
                ThemPhuLuc(truoc!, m.PhuLuc, homNay, phuCap);
                db.NhanVien.Add(nv);
                if (m.TaiKhoan is { } tk) lienKet.Add((tk, nv));
            }
            await db.SaveChangesAsync(c);
            foreach (var (tk, nv) in lienKet)
            {
                var u = await db.Users.FirstOrDefaultAsync(x => x.UserName == tk, c);
                if (u is { NhanVienId: null }) u.NhanVienId = nv.Id; // Q-3F-07: chỉ gắn khi chưa liên kết
            }
            await db.SaveChangesAsync(c);
            return 0;
        }, ct);
        logger.LogInformation("Đã seed dữ liệu mẫu: {SoNhanVien} nhân viên DEMO.", KichBanDuLieuMau.DanhSach().Count);
    }

    private static NhanVien TaoNhanVien(NhanVienMau m, int boPhanId, int chucDanhId, DateOnly homNay)
    {
        var dauTien = m.HopDong[0].TuNgay;
        return new NhanVien
        {
            MaNhanVien = m.Ma, HoTen = m.HoTen, TenKhongDau = ChuoiTiengViet.TaoKhoaTimKiem(m.HoTen), GioiTinh = m.GioiTinh,
            NgaySinh = new DateOnly(1996, 3, 15), BoPhanId = boPhanId, ChucDanhId = chucDanhId, NhomLaoDong = m.Nhom,
            NgayVaoLam = homNay.AddDays(Math.Min(dauTien, 0)), TrangThai = m.TrangThai, SoDienThoai = "0900000000",
            // Đủ trường bắt buộc của mẫu in (NLD.SoCCCD, NLD.DiaChiThuongTru…) – số CCCD giả, không trùng người thật có chủ đích.
            SoCCCD = $"0010960000{m.Ma[^2..]}", NgayCapCCCD = new DateOnly(2021, 6, 1), NoiCapCCCD = "Cục Cảnh sát QLHC về TTXH",
            DiaChiThuongTru = "Số 1 Ngõ Mẫu, Phường Mẫu, Hà Nội",
            NgayNghiViec = m.TrangThai == TrangThaiNhanVien.DaNghiViec ? homNay.AddDays(m.HopDong[^1].DenNgay ?? 0) : null,
            GhiChuNghiViec = m.TrangThai == TrangThaiNhanVien.DaNghiViec ? "Dữ liệu mẫu" : null,
        };
    }

    private static HopDong TaoHopDong(NhanVien nv, HopDongMau h, int stt, DateOnly homNay, int anCaId)
    {
        var tu = homNay.AddDays(h.TuNgay);
        var thuViec = h.Loai == LoaiHopDong.ThuViec;
        var daKy = h.TrangThai is TrangThaiHopDong.HieuLuc or TrangThaiHopDong.HetHan or TrangThaiHopDong.ChamDut;
        var hd = new HopDong
        {
            SoHopDong = $"{nv.MaNhanVien}-HD{stt}", Loai = h.Loai, NgayKy = daKy ? tu.AddDays(-3) : tu, NgayHieuLuc = tu,
            NgayHetHan = h.DenNgay is int d ? homNay.AddDays(d) : null, ChucDanhId = nv.ChucDanhId, BoPhanId = nv.BoPhanId,
            NhomLaoDong = nv.NhomLaoDong, LuongCoBan = h.LuongCoBan, LuongHieuQua = h.LuongHieuQua, LuongDongBaoHiem = h.LuongCoBan,
            TyLeLuongThuViec = thuViec ? 100m : null, LuongCoBanChinhThuc = thuViec ? h.LuongCoBan : null,
            LuongHieuQuaChinhThuc = thuViec ? h.LuongHieuQua : null, LuongChinhThucDuKien = thuViec ? h.LuongCoBan + h.LuongHieuQua : null,
            DiaDiemLamViec = "Khách sạn Mẫu", TrangThai = h.TrangThai, GhiChu = "Dữ liệu mẫu (DEMO)",
        };
        if (h.TrangThai == TrangThaiHopDong.ChamDut)
        {
            hd.NgayChamDut = hd.NgayHetHan;
            hd.LyDoChamDutLoai = LyDoChamDutHopDong.ThoaThuan;
            hd.LyDoChamDut = "Dữ liệu mẫu – nghỉ việc theo nguyện vọng";
        }
        hd.PhuCap.Add(new HopDongPhuCap { LoaiPhuCapId = anCaId, SoTien = 730_000m, NgayHieuLuc = tu });
        return hd;
    }

    private static void ThemPhuLuc(HopDong hd, IReadOnlyList<PhuLucMau> ds, DateOnly homNay, IReadOnlyDictionary<string, int> phuCap)
    {
        var stt = 0;
        foreach (var p in ds)
        {
            var tu = homNay.AddDays(p.TuNgay);
            var pl = new PhuLucHopDong
            {
                SoPhuLuc = $"{hd.SoHopDong}-PL{++stt:D2}", SoThuTu = stt, NgayKy = tu.AddDays(-3), NgayHieuLuc = tu,
                TrangThai = TrangThaiHopDong.HieuLuc, LuongCoBanMoi = p.LuongCoBanMoi, LuongDongBaoHiemMoi = p.LuongCoBanMoi,
            };
            hd.PhuLuc.Add(pl);
            if (p.MaPhuCapMoi is { } ma)
                hd.PhuCap.Add(new HopDongPhuCap { LoaiPhuCapId = phuCap[ma], SoTien = p.SoTienPhuCapMoi, NgayHieuLuc = tu, PhuLucHopDong = pl });
        }
    }
}
