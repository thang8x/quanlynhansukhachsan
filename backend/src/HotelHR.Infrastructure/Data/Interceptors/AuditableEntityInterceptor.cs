using HotelHR.Domain.Enums;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HotelHR.Infrastructure.Data.Interceptors;

/// <summary>
/// Trước khi lưu: điền audit (UTC), đổi xóa cứng thành soft delete, chụp giá trị cũ/mới.
/// Sau khi lưu: ghi <see cref="AuditLog"/> (lúc này khóa chính của bản ghi mới thêm đã có).
/// </summary>
public sealed class AuditableEntityInterceptor(ICurrentUser currentUser, TimeProvider time) : SaveChangesInterceptor
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private sealed record ThayDoiCho(EntityEntry Entry, HanhDongAudit HanhDong, string? GiaTriCu, string? GiaTriMoi);

    // Interceptor là singleton dùng chung nhiều DbContext => giữ trạng thái chờ theo từng context.
    private readonly ConditionalWeakTable<DbContext, List<ThayDoiCho>> _cho = new();

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        TruocKhiLuu(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        TruocKhiLuu(eventData.Context);
        return ValueTask.FromResult(result);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        if (GhiAuditLog(eventData.Context)) eventData.Context!.SaveChanges();
        return result;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (GhiAuditLog(eventData.Context)) await eventData.Context!.SaveChangesAsync(cancellationToken);
        return result;
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData) => _cho.Remove(eventData.Context!);

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _cho.Remove(eventData.Context!);
        return Task.CompletedTask;
    }

    private void TruocKhiLuu(DbContext? context)
    {
        if (context is null) return;
        var now = time.GetUtcNow().UtcDateTime;
        var nguoiDung = currentUser.TenDangNhap;
        var cho = new List<ThayDoiCho>();

        foreach (var entry in context.ChangeTracker.Entries().ToList())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted)) continue;

            var laXoa = false;
            if (entry is { State: EntityState.Deleted, Entity: ISoftDelete softDelete })
            {
                entry.State = EntityState.Modified;
                softDelete.DaXoa = true;
                laXoa = true;
            }

            if (entry.Entity is IAuditable auditable)
            {
                if (entry.State == EntityState.Added)
                {
                    auditable.NgayTao = now;
                    auditable.NguoiTao = nguoiDung;
                }
                else if (entry.State == EntityState.Modified)
                {
                    auditable.NgayCapNhat = now;
                    auditable.NguoiCapNhat = nguoiDung;
                    entry.Property(nameof(IAuditable.NgayTao)).IsModified = false;
                    entry.Property(nameof(IAuditable.NguoiTao)).IsModified = false;
                }
            }

            // Dòng sinh hàng loạt (bảng lương) – service ghi audit tổng hợp thay thế (module-6/03 KT-09).
            if (entry.Entity is BaseEntity and not IKhongGhiAuditDong)
                cho.Add(ChupThayDoi(entry, laXoa));
        }

        if (cho.Count > 0) _cho.AddOrUpdate(context, cho);
    }

    private bool GhiAuditLog(DbContext? context)
    {
        if (context is null || !_cho.TryGetValue(context, out var cho)) return false;
        _cho.Remove(context);

        var now = time.GetUtcNow().UtcDateTime;
        context.Set<AuditLog>().AddRange(cho.Select(c => new AuditLog
        {
            ThoiDiem = now,
            NguoiThucHien = currentUser.TenDangNhap,
            TenBang = c.Entry.Metadata.GetTableName() ?? c.Entry.Metadata.ClrType.Name,
            KhoaChinh = string.Join(",", c.Entry.Metadata.FindPrimaryKey()!.Properties.Select(p => c.Entry.Property(p.Name).CurrentValue)),
            HanhDong = c.HanhDong,
            GiaTriCu = c.GiaTriCu,
            GiaTriMoi = c.GiaTriMoi,
        }));
        return true;
    }

    private static ThayDoiCho ChupThayDoi(EntityEntry entry, bool laXoa)
    {
        var props = entry.Properties.Where(p => p.Metadata.Name != nameof(BaseEntity.RowVersion));
        switch (entry.State)
        {
            case EntityState.Added:
                return new(entry, HanhDongAudit.Them, null,
                    Json(props.Where(p => !p.Metadata.IsPrimaryKey()).ToDictionary(p => p.Metadata.Name, p => p.CurrentValue)));
            default:
                var doi = props.Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue)).ToList();
                return new(entry, laXoa ? HanhDongAudit.Xoa : HanhDongAudit.Sua,
                    Json(doi.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue)),
                    Json(doi.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue)));
        }
    }

    private static string Json(Dictionary<string, object?> values) => JsonSerializer.Serialize(values, JsonOptions);
}
