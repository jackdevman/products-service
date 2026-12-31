using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.ItemCode).HasMaxLength(50).IsRequired();
            builder.HasIndex(p => p.ItemCode).IsUnique();

            builder.Property(p => p.Description).HasMaxLength(500).IsRequired();
            builder.Property(p => p.Condition).HasMaxLength(50).IsRequired();

            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.Property(p => p.Cost).HasPrecision(18, 2);
        }
    }
}
