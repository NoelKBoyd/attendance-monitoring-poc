using Attendance.Domain.Enums;
using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.ToTable("attendance_record");
        builder.HasKey(r => r.RecordId);
        builder.Property(r => r.RecordId).HasColumnName("record_id");
        builder.Property(r => r.SessionId).HasColumnName("session_id");
        builder.Property(r => r.StudentUserId).HasColumnName("student_user_id");
        builder.Property(r => r.Source).HasColumnName("source_id").HasConversion<long>();
        builder.Property(r => r.Status).HasColumnName("status_id").HasConversion<long>();
        builder.Property(r => r.CreatedAt).HasColumnName("created_at");
        builder.Property(r => r.UpdatedAt).HasColumnName("updated_at");

        // One record per student per session. Also stops a repeated session open creating duplicates.
        builder.HasIndex(r => new { r.StudentUserId, r.SessionId }).IsUnique();

        builder.HasOne(r => r.Session).WithMany().HasForeignKey(r => r.SessionId);
        builder.HasOne(r => r.Student).WithMany().HasForeignKey(r => r.StudentUserId);
        builder.HasOne<LookupRow<AttendanceSource>>().WithMany().HasForeignKey(x => x.Source);
        builder.HasOne<LookupRow<AttendanceStatus>>().WithMany().HasForeignKey(x => x.Status);
    }
}
