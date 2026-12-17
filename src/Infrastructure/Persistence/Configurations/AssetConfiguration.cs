using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("assets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(250).IsRequired();
        builder.HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.VehicleDetails).WithOne()
            .HasForeignKey<VehicleDetails>(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.PropertyDetails).WithOne()
            .HasForeignKey<PropertyDetails>(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
    }
}
