using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AssetDocumentConfiguration : IEntityTypeConfiguration<AssetDocument>
{
    public void Configure(EntityTypeBuilder<AssetDocument> builder)
    {
        builder.ToTable("asset_documents");
        builder.HasKey(x => new { x.AssetId, x.DocumentId });
        builder.Property(x => x.AttachedAtUtc).IsRequired();

        builder.HasOne(x => x.Asset).WithMany()
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Document).WithMany()
            .HasForeignKey(x => x.DocumentId).OnDelete(DeleteBehavior.Cascade);
    }
}
