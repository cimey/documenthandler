using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class VehicleDetailsConfiguration : IEntityTypeConfiguration<VehicleDetails>
{
    public void Configure(EntityTypeBuilder<VehicleDetails> builder)
    {
        builder.ToTable("vehicle_details");
        builder.HasKey(x => x.AssetId);
        builder.Property(x => x.Make).HasMaxLength(100);
        builder.Property(x => x.Model).HasMaxLength(100);
        builder.Property(x => x.RegistrationPlate).HasMaxLength(32);
    }
}
