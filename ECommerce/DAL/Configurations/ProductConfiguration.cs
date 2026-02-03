using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.DAL.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
            builder.Property<int>("Id");
            builder.Property(p => p.Name).HasMaxLength(50).HasColumnType(SqlDbType.NVarChar.ToString()).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(150).HasColumnType(SqlDbType.NVarChar.ToString()).IsRequired();
            builder.Property(p => p.Price).HasMaxLength(20).HasColumnType(SqlDbType.Decimal.ToString()).IsRequired();
            
        }
    }
}
