using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Bước 9–10 – phụ cấp HĐ và ăn ca (BR-L-08, BR-L-09). Hàm thuần.</summary>
internal static class BuocPhuCap
{
    public static void Tinh(DuLieuKy d, NhanVienTinh nv, DongLuongTinh dong, CongKy? cong)
    {
        // Mỗi loại lấy phiên bản hiệu lực mới nhất ≤ ngày cuối kỳ (giả định 06 §7: không chia theo ngày trong kỳ).
        var theoLoai = nv.PhuCap.Where(p => p.NgayHieuLuc <= d.Ky.DenNgay)
            .GroupBy(p => p.LoaiPhuCapId)
            .Select(g => g.OrderByDescending(p => p.NgayHieuLuc).First());

        var coCanhBaoBh = false;
        foreach (var pc in theoLoai.OrderBy(p => p.MaLoai, StringComparer.Ordinal))
        {
            if (!d.KhoanTheoMa.TryGetValue(MaKhoanHeThong.PhuCap(pc.MaLoai), out var khoan)) continue;

            var mucMoiDonVi = pc.DonViTinh == DonViTinhPhuCap.TyLe
                ? (pc.TyLe ?? 0) / 100m * CoSo(pc.CoSoTinh, dong)
                : pc.SoTien ?? 0;
            if (mucMoiDonVi <= 0) continue;

            var (soLuong, tien) = pc.CachTinh switch
            {
                CachTinhPhuCap.TheoNgayCong => (dong.CongThucTe, mucMoiDonVi * dong.CongThucTe),
                CachTinhPhuCap.TheoGio => (cong?.GioLamThucTe ?? 0, mucMoiDonVi * (cong?.GioLamThucTe ?? 0)),
                CachTinhPhuCap.TheoQuy => (d.Ky.LaThangCuoiQuy ? 1m : 0m, d.Ky.LaThangCuoiQuy ? mucMoiDonVi : 0),
                _ => (dong.CongHuongLuong, dong.CongChuan > 0 ? mucMoiDonVi * dong.CongHuongLuong / dong.CongChuan : 0),
            };
            var soTien = LamTron.Tien(tien);
            if (soTien == 0) continue;

            dong.Them(new(khoan, soTien, soLuong, mucMoiDonVi,
                pc.DonViTinh == DonViTinhPhuCap.TyLe ? pc.TyLe : null));
            if (khoan.ChiuThue && pc.MucMienThue is > 0)
                dong.MienThueChuaLamTron += Math.Min(soTien, pc.MucMienThue.Value);
            if (pc.TinhBaoHiem && !coCanhBaoBh)
            {
                dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.PhuCapTinhBhNgoaiHd, nv.Id, pc.MaLoai));
                coCanhBaoBh = true;
            }
        }
    }

    /// <summary>Cơ sở tính phụ cấp tỷ lệ (Q7 M3): lương cơ bản / thỏa thuận (CB + HQ) / đóng BH của đoạn cuối.</summary>
    private static decimal CoSo(CoSoTinhPhuCap? coSo, DongLuongTinh dong) => coSo switch
    {
        CoSoTinhPhuCap.LuongThoaThuan => dong.LuongCoBan + dong.LuongHieuQua,
        CoSoTinhPhuCap.LuongDongBaoHiem => dong.LuongDongBaoHiem,
        _ => dong.LuongCoBan,
    };
}
