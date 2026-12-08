using Attendance.Domain.Enums;
using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class AttendanceHistoryEntryConfiguration : IEntityTypeConfiguration<AttendanceHistoryEntry>
{
    public void Configure(EntityTypeBuilder<AttendanceHistoryEntry> builder)
    {
        builder.ToTable("attendance_history");
        builder.HasKey(h => h.HistoryId);
        builder.Property(h => h.HistoryId).HasColumnName("history_id");
        builder.Property(h => h.RecordId).HasColumnName("record_id");
        builder.Property(h => h.ChangeType).HasColumnName("change_type_id").HasConversion<long>();
        builder.Property(h => h.PreviousStatus).HasColumnName("previous_status_id").HasConversion<long?>();
        builder.Property(h => h.NewStatus).HasColumnName("new_status_id").HasConversion<long>();
        builder.Property(h => h.Reason).HasColumnName("reason_id").HasConversion<long?>();
        builder.Property(h => h.Explanation).HasColumnName("explanation");
        builder.Property(h => h.ChangedByUserId).HasColumnName("changed_by_user_id");
        builder.Property(h => h.ChangedAt).HasColumnName("changed_at");

        builder.HasOne<AttendanceRecord>().WithMany().HasForeignKey(h => h.RecordId);
        builder.HasOne(h => h.ChangedBy).WithMany().HasForeignKey(h => h.ChangedByUserId);
        builder.HasOne<LookupRow<ChangeType>>().WithMany().HasForeignKey(x => x.ChangeType);
        builder.HasOne<LookupRow<AttendanceStatus>>().WithMany().HasForeignKey(x => x.PreviousStatus);
        builder.HasOne<LookupRow<AttendanceStatus>>().WithMany().HasForeignKey(x => x.NewStatus);
        builder.HasOne<LookupRow<CorrectionReason>>().WithMany().HasForeignKey(x => x.Reason);
    }
}
