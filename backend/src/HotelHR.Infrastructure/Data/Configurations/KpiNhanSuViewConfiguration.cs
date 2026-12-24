using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelHR.Infrastructure.Data.Configurations;

internal sealed class KpiNhanSuViewConfiguration : IEntityTypeConfiguration<KpiNhanSuView>
{
    public void Configure(EntityTypeBuilder<KpiNhanSuView> builder) =>
        builder.HasNoKey().ToView(DinhNghiaView.KpiNhanSu);
}
