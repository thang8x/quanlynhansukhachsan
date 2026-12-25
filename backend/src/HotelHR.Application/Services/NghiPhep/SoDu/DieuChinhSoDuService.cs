using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.SoDu;

/// <summary>HR điều chỉnh số dư tay và nhập số dư đầu kỳ (FR-SD-03, FR-SD-04; module-4/02 §3.1).</summary>
public interface IDieuChinhSoDuService
{
    Task<SoDuNghiDto> DieuChinhAsync(DieuChinhSoDuLenh lenh, CancellationToken ct = default);
    Task<KetQuaNhapSoDuDto> NhapDauKyAsync(Stream tep, CancellationToken ct = default);
    TepXuatDto TaoMauNhap();
}

public sealed class DieuChinhSoDuService(
    IAppDbContext db, ISoDuNghiService soDu, ISoDuNghiTruyVanService truyVan, IThamSoService thamSo,
    KhoTepXuat kho, ICurrentUser user, TimeProvider time) : IDieuChinhSoDuService
{
    public const decimal ToiDa = 400m;
    private const string QuyPhep = "PHEP";
    private const string QuyBu = "BU";
    private static readonly string[] TieuDeMau =
        ["Mã NV", "Họ tên (tham khảo)", "Quỹ (PHEP / BU)", "Năm phép", "Số lượng (ngày / giờ)", "Hạn dùng (dd/MM/yyyy)", "Ghi chú"];

    public async Task<SoDuNghiDto> DieuChinhAsync(DieuChinhSoDuLenh lenh, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(lenh.LyDo))
            throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Lý do điều chỉnh là bắt buộc.");
        KiemTra.BatBuoc(lenh.LyDo, "Lý do", 500);
        var loi = LoiLenh(lenh.LoaiQuy, lenh.SoLuong, lenh.NamPhep, lenh.NgayHieuLuc, lenh.NgayHetHan);
        if (loi is not null) throw new LoiNghiepVuException(KiemTra.MaLoi, loi);
        if (!await db.NhanVien.AnyAsync(n => n.Id == lenh.NhanVienId, ct))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
        await db.DamBaoKyMoAsync(lenh.NgayHieuLuc, lenh.NgayHieuLuc, ct);
        if (lenh.NamPhep is int nam) await DamBaoNamPhepMoAsync(nam, ct);
        var hanBu = lenh.LoaiQuy == LoaiQuyNghi.NghiBu && lenh.SoLuong > 0
            ? lenh.NgayHetHan ?? lenh.NgayHieuLuc.AddMonths(await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuHanThang, ct: ct))
            : (DateOnly?)null;

        await db.TrongTransactionAsync(async c =>
        {
            await soDu.KhoaNhanVienAsync(lenh.NhanVienId, c);
            await GhiAsync(lenh.NhanVienId, lenh.LoaiQuy, lenh.SoLuong, lenh.NamPhep, lenh.NgayHieuLuc, hanBu,
                lenh.LyDo!.Trim(), maNguon: null, c);
            await db.SaveChangesAsync(c);
            return true;
        }, ct);
        return (await truyVan.TinhAsync([lenh.NhanVienId], lenh.NamPhep ?? lenh.NgayHieuLuc.Year, ct))[lenh.NhanVienId];
    }

    public async Task<KetQuaNhapSoDuDto> NhapDauKyAsync(Stream tep, CancellationToken ct = default)
    {
        using var ms = new MemoryStream();
        await tep.CopyToAsync(ms, ct);
        ms.Position = 0;
        IReadOnlyList<IReadOnlyList<string>> bang;
        try
        {
            bang = XlsxDocDonGian.Doc(ms);
        }
        catch (InvalidDataException)
        {
            throw new LoiNghiepVuException(MaLoiNghiPhep.NhapSoDuLoi, "Tệp không phải .xlsx hợp lệ.", ["0: TEP_KHONG_HOP_LE"]);
        }

        var homNay = time.HomNay();
        var dong = await PhanTichAsync(bang, homNay, ct);
        if (dong.Loi.Count > 0)
            throw new LoiNghiepVuException(MaLoiNghiPhep.NhapSoDuLoi, "Tệp có dòng lỗi – chưa nhập dòng nào.", dong.Loi);
        await db.DamBaoKyMoAsync(homNay, homNay, ct);

        var soMoi = await db.TrongTransactionAsync(async c =>
        {
            var dem = 0;
            foreach (var d in dong.HopLe)
            {
                await soDu.KhoaNhanVienAsync(d.NhanVienId, c);
                var ma = $"DAUKY:{(d.Quy == LoaiQuyNghi.PhepNam ? QuyPhep : QuyBu)}:{d.Nam}";
                if (await GhiAsync(d.NhanVienId, d.Quy, d.SoLuong, d.Quy == LoaiQuyNghi.PhepNam ? d.Nam : null, homNay,
                        d.HanDung, d.GhiChu ?? "Nhập số dư đầu kỳ", ma, c))
                    dem++;
            }
            await db.SaveChangesAsync(c);
            return dem;
        }, ct);
        return new KetQuaNhapSoDuDto(dong.HopLe.Count, soMoi);
    }

    public TepXuatDto TaoMauNhap()
    {
        var nam = time.HomNay().Year.ToString(CultureInfo.InvariantCulture);
        var vd = new List<IReadOnlyList<string?>>
        {
            new[] { "NV0001", "Nguyễn Văn A", QuyPhep, nam, "5", null, "Phép còn lại khi chuyển hệ thống" },
            new[] { "NV0001", "Nguyễn Văn A", QuyBu, nam, "8", $"31/03/{nam}", "Giờ nghỉ bù còn lại" },
        };
        var bytes = XlsxDonGian.Tao("SoDuDauKy", TieuDeMau, vd);
        return kho.Luu(user.Id ?? 0, "mau-nhap-so-du-dau-ky.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    /// <summary>Ghi một điều chỉnh (âm ⇒ kiểm số dư; nghỉ bù âm tiêu nguồn FIFO). Trả false nếu khóa nguồn đã có.</summary>
    private async Task<bool> GhiAsync(int nvId, LoaiQuyNghi quy, decimal soLuong, int? namPhep, DateOnly ngay,
        DateOnly? hanBu, string ghiChu, string? maNguon, CancellationToken ct)
    {
        SoDuNghi Moi(decimal sl, DateOnly? han, int? gocId) => new()
        {
            NhanVienId = nvId, LoaiQuy = quy, LoaiButToan = LoaiButToanNghi.DieuChinh, SoLuong = sl, NamPhep = namPhep,
            NgayHieuLuc = ngay, NgayHetHan = han, ButToanGocId = gocId, MaNguon = maNguon, GhiChu = ghiChu,
        };
        if (quy == LoaiQuyNghi.PhepNam)
        {
            var han = await soDu.HanTonAsync(namPhep!.Value, ct);
            if (soLuong < 0)
            {
                var khaDung = (await soDu.KhaDungPhepAsync(nvId, ct: ct)).GetValueOrDefault(namPhep.Value);
                if (khaDung + soLuong < 0)
                    throw new LoiNghiepVuException(MaLoiNghiPhep.SoDuPhepKhongDu, "Số dư phép năm không đủ để giảm.",
                        [khaDung.ToString(CultureInfo.InvariantCulture)]);
            }
            // Điều chỉnh sau hạn tồn: không gắn hạn (CK_SoDuNghi_NgayHetHan; không bị coi là gia hạn riêng).
            return await soDu.GhiNeuChuaCoAsync(Moi(soLuong, han >= ngay ? han : null, null), ct);
        }
        if (soLuong > 0) return await soDu.GhiNeuChuaCoAsync(Moi(soLuong, hanBu, null), ct);
        if (maNguon is not null && await db.SoDuNghi.AnyAsync(x => x.NhanVienId == nvId && x.MaNguon == maNguon, ct))
            return false;
        var phanBo = await soDu.PhanBoNghiBuAsync(nvId, ngay, -soLuong, ct: ct);
        for (var i = 0; i < phanBo.Count; i++)
        {
            // Khóa nguồn chỉ gắn phần đầu (unique theo NV) – các phần sau cùng lần nhập.
            var bt = Moi(-phanBo[i].SoGio, phanBo[i].HanDung, phanBo[i].ButToanGocId);
            bt.MaNguon = i == 0 ? maNguon : null;
            db.SoDuNghi.Add(bt);
        }
        return true;
    }

    private sealed record DongNhap(int NhanVienId, LoaiQuyNghi Quy, int Nam, decimal SoLuong, DateOnly? HanDung, string? GhiChu);

    /// <summary>Kiểm từng dòng (bỏ tiêu đề, dòng trống); lỗi dạng "số dòng: MÃ" cho FE dịch.</summary>
    private async Task<(List<DongNhap> HopLe, List<string> Loi)> PhanTichAsync(
        IReadOnlyList<IReadOnlyList<string>> bang, DateOnly homNay, CancellationToken ct)
    {
        var hopLe = new List<DongNhap>();
        var loi = new List<string>();
        var maNv = bang.Skip(1).Select(d => O(d, 0).ToUpperInvariant()).Where(m => m.Length > 0).Distinct().ToList();
        var nvTheoMa = await db.NhanVien.AsNoTracking().Where(n => maNv.Contains(n.MaNhanVien))
            .ToDictionaryAsync(n => n.MaNhanVien.ToUpperInvariant(), n => n.Id, ct);
        var namDaChot = await db.KyPhepNam.AsNoTracking().Where(k => k.TrangThai != TrangThaiKyPhep.Mo)
            .Select(k => k.Nam).ToListAsync(ct);
        var hanBuMacDinh = homNay.AddMonths(await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuHanThang, ct: ct));
        var daCo = new HashSet<(int, LoaiQuyNghi, int)>();
        for (var i = 1; i < bang.Count; i++)
        {
            var d = bang[i];
            if (d.All(string.IsNullOrWhiteSpace)) continue;
            var so = (i + 1).ToString(CultureInfo.InvariantCulture);
            void Loi(string ma) => loi.Add($"{so}: {ma}");
            if (!nvTheoMa.TryGetValue(O(d, 0).ToUpperInvariant(), out var nvId)) { Loi("MA_NV_KHONG_TON_TAI"); continue; }
            LoaiQuyNghi? quy = O(d, 2).ToUpperInvariant() switch
            {
                QuyPhep => LoaiQuyNghi.PhepNam, QuyBu => LoaiQuyNghi.NghiBu, _ => null,
            };
            if (quy is null) { Loi("QUY_KHONG_HOP_LE"); continue; }
            if (!int.TryParse(O(d, 3), NumberStyles.Integer, CultureInfo.InvariantCulture, out var nam)
                || nam is < 2000 or > 2100) { Loi("NAM_KHONG_HOP_LE"); continue; }
            if (!decimal.TryParse(O(d, 4).Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var sl)
                || LoiLenh(quy.Value, sl, quy == LoaiQuyNghi.PhepNam ? nam : null, homNay, null) is not null)
            { Loi("SO_LUONG_KHONG_HOP_LE"); continue; }
            DateOnly? han = null;
            if (quy == LoaiQuyNghi.NghiBu && sl > 0)
            {
                han = O(d, 5).Length == 0 ? hanBuMacDinh : DocNgay(O(d, 5));
                if (han is null || han <= homNay) { Loi("HAN_KHONG_HOP_LE"); continue; }
            }
            if (quy == LoaiQuyNghi.PhepNam && namDaChot.Contains(nam)) { Loi("NAM_PHEP_DA_CHOT"); continue; }
            if (!daCo.Add((nvId, quy.Value, nam))) { Loi("TRUNG_DONG"); continue; }
            var ghiChu = O(d, 6);
            hopLe.Add(new DongNhap(nvId, quy.Value, nam, sl, han, ghiChu.Length == 0 ? null : ghiChu[..Math.Min(500, ghiChu.Length)]));
        }
        if (hopLe.Count == 0 && loi.Count == 0) loi.Add("0: TEP_RONG");
        return (hopLe, loi);
    }

    private static string O(IReadOnlyList<string> d, int i) => i < d.Count ? d[i].Trim() : "";

    /// <summary>dd/MM/yyyy, yyyy-MM-dd hoặc số ngày kiểu Excel.</summary>
    private static DateOnly? DocNgay(string s)
    {
        if (DateOnly.TryParseExact(s, ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"], CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var d)) return d;
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var so) && so is > 1 and < 80000
            ? DateOnly.FromDateTime(DateTime.FromOADate(so))
            : null;
    }

    private async Task DamBaoNamPhepMoAsync(int nam, CancellationToken ct)
    {
        if (await db.KyPhepNam.AnyAsync(k => k.Nam == nam && k.TrangThai != TrangThaiKyPhep.Mo, ct))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KyPhepDaChot, $"Năm phép {nam} đã chốt.",
                [nam.ToString(CultureInfo.InvariantCulture)]);
    }

    /// <summary>Kiểm tra cú pháp một điều chỉnh; null = hợp lệ.</summary>
    internal static string? LoiLenh(LoaiQuyNghi quy, decimal soLuong, int? namPhep, DateOnly ngay, DateOnly? han)
    {
        if (soLuong == 0 || Math.Abs(soLuong) > ToiDa || decimal.Round(soLuong, 2) != soLuong)
            return "Số lượng khác 0, tối đa 2 chữ số thập phân.";
        if (quy == LoaiQuyNghi.PhepNam && namPhep is not (>= 2000 and <= 2100)) return "Năm phép bắt buộc với quỹ phép.";
        if (quy == LoaiQuyNghi.NghiBu && namPhep is not null) return "Quỹ nghỉ bù không có năm phép.";
        if (quy == LoaiQuyNghi.NghiBu && han is DateOnly h && h <= ngay) return "Hạn dùng phải sau ngày hiệu lực.";
        return null;
    }
}
