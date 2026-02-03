using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.DAL.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Brand> builder)
        {
            builder.Property<int>("Id");
            builder.Property(b => b.Name).HasMaxLength(100).HasColumnType(SqlDbType.NVarChar.ToString()).IsRequired();
            builder.Property(b => b.Description).HasMaxLength(100).HasColumnType(SqlDbType.NVarChar.ToString()).IsRequired();
        }
    }
}
