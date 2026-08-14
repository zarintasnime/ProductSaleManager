using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductSaleApi.Domain.Entities;
using ProductSaleApi.Persistence.Seed;

namespace ProductSaleApi.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Picture)
            .HasMaxLength(260);

        builder.HasIndex(p => p.ProductName);

        builder.HasMany(p => p.Sales)
            .WithOne(s => s.Product!)
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(SeedData.Products);
    }
}
