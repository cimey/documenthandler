using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.AuthSubject).HasColumnName("auth_subject").HasMaxLength(200).IsRequired();
        builder.Property(x => x.AuthProvider).HasColumnName("auth_provider").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(250).IsRequired();
        builder.Property(x => x.EmailVerified).HasColumnName("email_verified").IsRequired();
        builder.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(20);
        builder.Property(x => x.Company).HasColumnName("company").HasMaxLength(250);
        builder.Property(x => x.Country).HasColumnName("country").HasMaxLength(100);
        builder.Property(x => x.Avatar).HasColumnName("avatar").HasMaxLength(500);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(x => x.LastLoginUtc).HasColumnName("last_login_utc");
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.HasIndex(x => x.AuthSubject).IsUnique();
        builder.HasIndex(x => x.Email);
    }
}
