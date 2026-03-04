using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Configurations
{
    public class ProductsConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.ProductId);

            builder.Property(p => p.ProductId).HasColumnName("ProductId");
            builder.Property(p => p.Name).HasColumnName("Name");
            builder.Property(p => p.Status).HasColumnName("Status");
            builder.Property(p => p.Stock).HasColumnName("Stock");
            builder.Property(p => p.Description).HasColumnName("Description");
            builder.Property(p => p.Price).HasColumnName("Price").HasColumnType("decimal(18,2)");
        }
    }
}
