using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>Áp dụng QĐ (FR-QD-04, 07; BR-14…16) – mỗi QĐ một transaction (02 §7.2); job áp dụng QĐ đến hạn.</summary>
public interface IApDungQuyetDinhService
{
    /// <summary>HR bấm áp dụng: QĐ phải <c>DaKy</c> và ngày hiệu lực ≤ hôm nay.</summary>
    Task<QuyetDinhDto> ApDungAsync(int id, string rowVersion, CancellationToken ct = default);

    /// <summary>Job: áp dụng mọi QĐ đã ký đến hạn; lỗi một QĐ ghi <c>LoiApDung</c> + log, không dừng lô.</summary>
    Task<KetQuaApDungLoDto> ApDungDenHanAsync(CancellationToken ct = default);
}

public sealed partial class ApDungQuyetDinhService(
    IAppDbContext db, ApDungTheoLoai theoLoai, IThuHoiTaiKhoanNhanVien taiKhoan, ICurrentUser user, TimeProvider time,
    ILogger<ApDungQuyetDinhService> logger) : IApDungQuyetDinhService
{
    private const string NguoiThucHienJob = "he-thong";
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public async Task<QuyetDinhDto> ApDungAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var (qd, taiKhoanId) = await db.TrongTransactionAsync(c => ApDungMotAsync(id, rowVersion, tuDong: false, c), ct);
        if (taiKhoanId is int tk) taiKhoan.XoaCachePhien(tk);
        return QuyetDinhDto.Tu(qd);
    }

    public async Task<KetQuaApDungLoDto> ApDungDenHanAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var dsId = await db.QuyetDinhNhanSu.AsNoTracking()
            .Where(x => x.TrangThai == TrangThaiQuyetDinh.DaKy && x.NgayHieuLuc <= homNay)
            .OrderBy(x => x.NgayHieuLuc).ThenBy(x => x.Id)
            .Select(x => x.Id).ToListAsync(ct);

        int thanhCong = 0, loi = 0;
        foreach (var id in dsId)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var (_, taiKhoanId) = await db.TrongTransactionAsync(c => ApDungMotAsync(id, null, tuDong: true, c), ct);
                if (taiKhoanId is int tk) taiKhoan.XoaCachePhien(tk);
                thanhCong++;
            }
            catch (Exception ex) when (ex is LoiNghiepVuException or DbUpdateException)
            {
                loi++;
                LogApDungLoi(logger, id, ex.Message);
                await GhiLoiAsync(id, ex.Message, ct);
            }
        }
        return new KetQuaApDungLoDto(thanhCong, loi);
    }

    private async Task<(QuyetDinhNhanSu Qd, int? TaiKhoanId)> ApDungMotAsync(
        int id, string? rowVersion, bool tuDong, CancellationToken ct)
    {
        var qd = await db.QuyetDinhNhanSu.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiQuyetDinh.KhongTonTai, "Quyết định không tồn tại.");
        if (rowVersion is not null) db.KiemTra(qd, rowVersion);
        if (qd.TrangThai == TrangThaiQuyetDinh.Nhap)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.ChuaKy, "Quyết định chưa được ký.");
        var moi = MayTrangThaiQuyetDinh.May.Chuyen(qd.TrangThai, HanhDongQuyetDinh.ApDung);
        if (qd.NgayHieuLuc > time.HomNay())
            throw new LoiNghiepVuException(MaLoiQuyetDinh.ChuaDenHieuLuc,
                $"Quyết định có hiệu lực từ {qd.NgayHieuLuc:dd/MM/yyyy} – chưa áp dụng được.");
        // TODO(M5): chặn áp dụng vào kỳ lương đã khóa.

        var nv = await db.NhanVien.FirstAsync(x => x.Id == qd.NhanVienId, ct);
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");

        var taiKhoanId = await theoLoai.ApDungAsync(qd, nv, ct);
        var now = time.GetUtcNow().UtcDateTime;
        qd.TrangThai = moi;
        qd.ThoiDiemApDung = now;
        qd.LoiApDung = null;
        db.AuditLog.Add(new AuditLog
        {
            ThoiDiem = now,
            NguoiThucHien = tuDong ? NguoiThucHienJob : user.TenDangNhap,
            TenBang = nameof(QuyetDinhNhanSu),
            KhoaChinh = qd.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),
            HanhDong = HanhDongAudit.Sua,
            GiaTriMoi = JsonSerializer.Serialize(
                new { HanhDong = "ApDungQuyetDinh", qd.SoQuyetDinh, Loai = qd.Loai.ToString(), TuDong = tuDong }, JsonOptions),
        });
        await db.LuuCoKiemTraAsync(ct);
        return (qd, taiKhoanId);
    }

    /// <summary>Ghi lỗi lần áp dụng tự động để HR thấy trên chi tiết QĐ (transaction trước đã rollback).</summary>
    private async Task GhiLoiAsync(int id, string thongDiep, CancellationToken ct)
    {
        try
        {
            await db.TrongTransactionAsync(async c =>
            {
                var qd = await db.QuyetDinhNhanSu.FirstAsync(x => x.Id == id, c);
                qd.LoiApDung = thongDiep.Length > KiemTraQuyetDinh.DoDaiLyDo ? thongDiep[..KiemTraQuyetDinh.DoDaiLyDo] : thongDiep;
                await db.SaveChangesAsync(c);
                return 0;
            }, ct);
        }
        catch (DbUpdateException ex)
        {
            LogApDungLoi(logger, id, ex.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Áp dụng tự động quyết định {Id} thất bại: {ThongDiep}")]
    private static partial void LogApDungLoi(ILogger logger, int id, string thongDiep);
}
