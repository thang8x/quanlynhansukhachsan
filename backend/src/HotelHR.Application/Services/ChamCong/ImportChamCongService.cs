using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Tệp tải lên cho import chấm công.</summary>
public sealed record TepChamCong(string TenFile, long KichThuoc, Stream NoiDung);

/// <summary>Lịch sử một lần import (04 §1 <c>LichSuImport</c>); <c>Loi</c> tối đa 200 dòng đầu.</summary>
public sealed record LichSuImportDto(int Id, string TenFile, DateTime ThoiDiem, string NguoiTao, int SoDongHopLe, int SoDongLoi,
    IReadOnlyList<LoiDongImportDto> Loi);

/// <summary>Import log chấm công Excel (module-5/02 §9), tệp mẫu, lịch sử import.</summary>
public interface IImportChamCongService
{
    Task<LichSuImportDto> ImportAsync(TepChamCong tep, CancellationToken ct = default);
    TepXuatDto TepMau();
    Task<IReadOnlyList<LichSuImportDto>> DanhSachLichSuAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
    Task<LichSuImportDto?> ChiTietLichSuAsync(int id, CancellationToken ct = default);
}

public sealed class ImportChamCongService(IAppDbContext db, ICurrentUser user, IThamSoService thamSo, INgayCongService ngayCong,
    KhoTepXuat kho, TimeProvider time) : IImportChamCongService
{
    public const long KichThuocToiDa = 5 * 1024 * 1024;
    public const int SoLoiTraVe = 200;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<LichSuImportDto> ImportAsync(TepChamCong tep, CancellationToken ct = default)
    {
        DamBaoXemToanKs(DanhSachQuyen.ChamCongImport);
        if (!tep.TenFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || tep.KichThuoc is <= 0 or > KichThuocToiDa)
            throw TepKhongHopLe();
        var bang = await DocAsync(tep.NoiDung, ct);
        if (bang.Count == 0 || !KiemTraDongChamCong.DungTieuDe(bang[0]))
            throw new LoiNghiepVuException(MaLoiChamCong.TepSaiMau, "Tiêu đề cột không đúng mẫu.");
        var toiDa = await thamSo.LaySoNguyenAsync(MaThamSo.CcImportToiDaDong, ct: ct);
        var duLieu = bang.Skip(1).ToList();
        if (duLieu.Count > toiDa)
            throw new LoiNghiepVuException(MaLoiChamCong.TepQuaNhieuDong, $"Tệp vượt {toiDa} dòng.", [$"{toiDa}"]);

        var maNv = duLieu.Where(d => d.Count > 0).Select(d => d[0].Trim().ToUpperInvariant()).Where(m => m.Length > 0).Distinct().ToList();
        var nhanVien = await db.NhanVien.AsNoTracking().Where(n => maNv.Contains(n.MaNhanVien))
            .Select(n => new { n.MaNhanVien, v = new NhanVienImport(n.Id, n.NgayVaoLam, n.NgayNghiViec) })
            .ToDictionaryAsync(x => x.MaNhanVien.ToUpperInvariant(), x => x.v, ct);
        var homNay = time.HomNay();
        var kyChot = await db.KhoangDaChotAsync(homNay.AddYears(-2), homNay, ct);
        var (hopLe, loi) = KiemTraDongChamCong.Kiem(duLieu, nhanVien, kyChot, homNay);

        var lichSu = new LichSuImportChamCong
        {
            TenFile = Path.GetFileName(tep.TenFile), SoDongHopLe = hopLe.Count, SoDongLoi = loi.Count,
            ChiTietLoi = loi.Count == 0 ? null : JsonSerializer.Serialize(loi, Json),
        };
        await db.TrongTransactionAsync(async c =>
        {
            db.LichSuImportChamCong.Add(lichSu);
            await db.SaveChangesAsync(c);
            // Ghi đè theo NV + ngày ghi nhận: log import cũ của các cặp có trong tệp bị xóa mềm.
            var nvIds = hopLe.Select(h => h.NhanVienId).Distinct().ToList();
            var ngays = hopLe.Select(h => h.Ngay).Distinct().ToList();
            var cap = hopLe.Select(h => (h.NhanVienId, h.Ngay)).ToHashSet();
            var cu = await db.LogChamCong.Where(l => l.Nguon == NguonChamCong.ImportExcel && nvIds.Contains(l.NhanVienId)
                && l.NgayGhiNhan != null && ngays.Contains(l.NgayGhiNhan.Value) && l.LichSuImportId != lichSu.Id).ToListAsync(c);
            foreach (var l in cu.Where(l => cap.Contains((l.NhanVienId, l.NgayGhiNhan!.Value)))) db.LogChamCong.Remove(l);
            foreach (var h in hopLe)
                foreach (var t in new[] { h.Vao, h.Ra }.OfType<DateTime>())
                    db.LogChamCong.Add(new LogChamCong
                    {
                        NhanVienId = h.NhanVienId, ThoiDiem = time.SangUtc(t), Nguon = NguonChamCong.ImportExcel,
                        LichSuImportId = lichSu.Id, NgayGhiNhan = h.Ngay,
                    });
            await db.LuuCoKiemTraAsync(c);
            return true;
        }, ct);

        if (hopLe.Count > 0)
            await ngayCong.TinhLaiAsync([.. hopLe.Select(h => h.NhanVienId).Distinct()],
                hopLe.Min(h => h.Ngay).AddDays(-1), hopLe.Max(h => h.Ngay).AddDays(1), ct);
        return SangDto(lichSu, loi);
    }

    public TepXuatDto TepMau()
    {
        DamBaoXemToanKs(DanhSachQuyen.ChamCongImport);
        var hom = time.HomNay().AddDays(-1).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        var bytes = XlsxDonGian.Tao("ChamCong", KiemTraDongChamCong.TieuDe,
            [new[] { "NV0001", hom, "05:58", "14:03" }, new[] { "NV0002", hom, "21:55", "06:02" }]);
        return kho.Luu(user.Id ?? 0, "mau-import-cham-cong.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    public async Task<IReadOnlyList<LichSuImportDto>> DanhSachLichSuAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        DamBaoXemToanKs(DanhSachQuyen.ChamCongXem);
        var tu = time.SangUtc(tuNgay.ToDateTime(TimeOnly.MinValue));
        var den = time.SangUtc(denNgay.AddDays(1).ToDateTime(TimeOnly.MinValue));
        var ds = await db.LichSuImportChamCong.AsNoTracking().Where(x => x.NgayTao >= tu && x.NgayTao < den)
            .OrderByDescending(x => x.NgayTao).ToListAsync(ct);
        return [.. ds.Select(x => SangDto(x, []))];
    }

    public async Task<LichSuImportDto?> ChiTietLichSuAsync(int id, CancellationToken ct = default)
    {
        DamBaoXemToanKs(DanhSachQuyen.ChamCongXem);
        var x = await db.LichSuImportChamCong.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, ct);
        return x is null ? null : SangDto(x, x.ChiTietLoi is null ? [] : JsonSerializer.Deserialize<List<LoiDongImportDto>>(x.ChiTietLoi, Json) ?? []);
    }

    private static LichSuImportDto SangDto(LichSuImportChamCong x, IReadOnlyList<LoiDongImportDto> loi) =>
        new(x.Id, x.TenFile, DateTime.SpecifyKind(x.NgayTao, DateTimeKind.Utc), x.NguoiTao ?? "", x.SoDongHopLe, x.SoDongLoi,
            [.. loi.Take(SoLoiTraVe)]);

    private static async Task<IReadOnlyList<IReadOnlyList<string>>> DocAsync(Stream tep, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await tep.CopyToAsync(ms, ct);
        ms.Position = 0;
        try
        {
            // Kích thước tệp đã giới hạn 5 MB ⇒ đọc hết rồi đếm dòng (phân biệt E8018 với tệp hỏng).
            return XlsxDocDonGian.Doc(ms, int.MaxValue);
        }
        catch (InvalidDataException)
        {
            throw TepKhongHopLe();
        }
    }

    /// <summary>Import và lịch sử import chỉ cho phạm vi toàn khách sạn (04 §2.3).</summary>
    private void DamBaoXemToanKs(string maQuyen)
    {
        var pv = user.PhamVi(maQuyen);
        if (pv is null || (maQuyen != DanhSachQuyen.ChamCongImport && pv != PhamViDuLieu.ToanKhachSan))
            throw new LoiNghiepVuException(CaLich.PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    private static LoiNghiepVuException TepKhongHopLe() =>
        new(MaLoiChamCong.TepKhongHopLe, "Tệp không phải .xlsx hợp lệ hoặc vượt 5 MB.");
}
