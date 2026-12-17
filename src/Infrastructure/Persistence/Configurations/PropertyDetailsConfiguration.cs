using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PropertyDetailsConfiguration : IEntityTypeConfiguration<PropertyDetails>
{
    public void Configure(EntityTypeBuilder<PropertyDetails> builder)
    {
        builder.ToTable("property_details");
        builder.HasKey(x => x.AssetId);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.PropertyKind).HasMaxLength(100);
    }
}
