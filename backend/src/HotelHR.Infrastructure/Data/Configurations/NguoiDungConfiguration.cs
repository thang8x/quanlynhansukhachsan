using HotelHR.Infrastructure.Data.Seed;
using HotelHR.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class NguoiDungConfiguration : IEntityTypeConfiguration<NguoiDung>
{
    public void Configure(EntityTypeBuilder<NguoiDung> b)
    {
        b.ToTable("NguoiDung");
        b.Property(x => x.HoTen).HasMaxLength(200).IsRequired();
        b.Property(x => x.GhiChu).HasMaxLength(500);

        // Một hồ sơ nhân viên liên kết tối đa một tài khoản.
        b.HasIndex(x => x.NhanVienId).IsUnique().HasFilter("[NhanVienId] IS NOT NULL");
        b.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class VaiTroConfiguration : IEntityTypeConfiguration<VaiTro>
{
    public void Configure(EntityTypeBuilder<VaiTro> b)
    {
        b.ToTable("VaiTro");
        b.Property(x => x.TenHienThi).HasMaxLength(100).IsRequired();
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.HasData(VaiTroMacDinh.VaiTro());
    }
}

// Các bảng phụ của ASP.NET Identity – đổi tên sang quy ước tiếng Việt (PRD §8).
internal sealed class NguoiDungVaiTroConfiguration : IEntityTypeConfiguration<IdentityUserRole<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<int>> b) => b.ToTable("NguoiDungVaiTro");
}

internal sealed class NguoiDungClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserClaim<int>> b) => b.ToTable("NguoiDungClaim");
}

internal sealed class VaiTroClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<int>>
{
    public void Configure(EntityTypeBuilder<IdentityRoleClaim<int>> b) => b.ToTable("VaiTroClaim");
}

internal sealed class NguoiDungDangNhapNgoaiConfiguration : IEntityTypeConfiguration<IdentityUserLogin<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserLogin<int>> b) => b.ToTable("NguoiDungDangNhapNgoai");
}

internal sealed class NguoiDungTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserToken<int>> b) => b.ToTable("NguoiDungToken");
}

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.ToTable("RefreshToken");
        b.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Cascade);
    }
}
