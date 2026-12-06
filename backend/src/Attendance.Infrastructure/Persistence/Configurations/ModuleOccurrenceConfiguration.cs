using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class ModuleOccurrenceConfiguration : IEntityTypeConfiguration<ModuleOccurrence>
{
    public void Configure(EntityTypeBuilder<ModuleOccurrence> builder)
    {
        builder.ToTable("module_occurrence");
        builder.HasKey(o => o.OccurrenceId);
        builder.Property(o => o.OccurrenceId).HasColumnName("occurrence_id");
        builder.Property(o => o.ModuleId).HasColumnName("module_id");
        builder.Property(o => o.AcademicYear).HasColumnName("academic_year");
        builder.Property(o => o.Semester).HasColumnName("semester");

        builder.HasOne(o => o.Module).WithMany().HasForeignKey(o => o.ModuleId);
    }
}
