using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("module");
        builder.HasKey(m => m.ModuleId);
        builder.Property(m => m.ModuleId).HasColumnName("module_id");
        builder.Property(m => m.Code).HasColumnName("code");
        builder.HasIndex(m => m.Code).IsUnique();
        builder.Property(m => m.Title).HasColumnName("title");
    }
}
