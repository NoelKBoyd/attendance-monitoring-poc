using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("app_user");
        builder.HasKey(u => u.UserId);
        builder.Property(u => u.UserId).HasColumnName("user_id");
        builder.Property(u => u.UniversityId).HasColumnName("university_id");
        builder.HasIndex(u => u.UniversityId).IsUnique();
        builder.Property(u => u.DisplayName).HasColumnName("display_name");
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash");
        builder.Property(u => u.CreatedAt).HasColumnName("created_at");

        // user_role join table
        builder.HasMany(u => u.Roles)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "user_role",
                right => right.HasOne<Role>().WithMany().HasForeignKey("role_id"),
                left => left.HasOne<AppUser>().WithMany().HasForeignKey("user_id"));
    }
}
