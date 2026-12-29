using System.Globalization;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>
/// Engine tính lương – thuần, không I/O, tất định (module-6/02 §4, M6-AN-07 §3, KT-06 tuần tự).
/// Pha 1 theo NV (thu nhập + điểm SVC) → pha 2 toàn kỳ (phân bổ SVC) → pha 3 theo NV (khấu trừ, thực lĩnh).
/// </summary>
public static class EngineLuong
{
    public static KetQuaKy Tinh(DuLieuKy d)
    {
        var canhBaoBang = new List<CanhBaoTinh>();

        // Pha 1.
        var dong = new List<DongLuongTinh>(d.NhanVien.Count);
        foreach (var nv in d.NhanVien.OrderBy(x => x.Id))
        {
            if (nv.HopDong is null) continue;
            var x = BuocThuNhap.Tinh(d, nv);
            if (nv.Cong is null && nv.SoHopDongTrongKy > 0)
                x.CanhBao.Add(CanhBaoTinh.Chan(MaCanhBaoLuong.ThieuBangCong, nv.Id));
            dong.Add(x);
        }

        // Pha 2 – SVC (bước 11, BR-L-10).
        var phanBo = PhanBoSVC.Chia(d.Ky.QuySVC, [.. dong.Select(x => (x.NhanVien.Id, x.DiemSVC))]);
        if (d.Ky.QuySVC > 0 && phanBo.Count == 0)
            canhBaoBang.Add(CanhBaoTinh.Chan(MaCanhBaoLuong.QuySvcChuaPhanBo, null, d.Ky.QuySVC.ToString("0", CultureInfo.InvariantCulture)));
        var khoanSvc = d.Khoan(MaKhoanHeThong.Svc);
        foreach (var x in dong)
            if (phanBo.TryGetValue(x.NhanVien.Id, out var tien))
                x.Them(new(khoanSvc, tien, Math.Round(x.DiemSVC, 4, MidpointRounding.AwayFromZero)));

        // Pha 3.
        foreach (var x in dong) BuocKhauTru.Tinh(d, x);

        return new KetQuaKy(dong, canhBaoBang);
    }
}
