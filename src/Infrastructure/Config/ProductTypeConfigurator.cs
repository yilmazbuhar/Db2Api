using Db2Api.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Db2Api.Infrastructure;

public class ProductTypeConfigurator : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);
    }
}
