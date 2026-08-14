using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductSaleApi.Domain.Entities;
using ProductSaleApi.Persistence.Seed;

namespace ProductSaleApi.Persistence.Configurations;

public sealed class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(s => s.SaleId);

        builder.Property(s => s.Date)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(s => s.Quantity)
            .IsRequired();

        builder.HasIndex(s => s.Date);

        builder.HasData(SeedData.Sales);
    }
}
