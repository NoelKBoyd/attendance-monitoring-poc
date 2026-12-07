using Attendance.Domain.Enums;
using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class RegistrationAttemptConfiguration : IEntityTypeConfiguration<RegistrationAttempt>
{
    public void Configure(EntityTypeBuilder<RegistrationAttempt> builder)
    {
        builder.ToTable("registration_attempt");
        builder.HasKey(a => a.AttemptId);
        builder.Property(a => a.AttemptId).HasColumnName("attempt_id");
        builder.Property(a => a.RecordId).HasColumnName("record_id");
        builder.Property(a => a.AttemptNo).HasColumnName("attempt_no");
        builder.Property(a => a.Outcome).HasColumnName("outcome_id").HasConversion<long>();
        // The schema says integer, the class diagram says short: stored as integer, read back as short.
        builder.Property(a => a.DistanceMetres).HasColumnName("distance_m").HasConversion<int?>();
        builder.Property(a => a.AttemptedAt).HasColumnName("attempted_at");

        builder.HasOne<AttendanceRecord>().WithMany().HasForeignKey(a => a.RecordId);
        builder.HasOne<LookupRow<VerificationOutcome>>().WithMany().HasForeignKey(x => x.Outcome);
        builder.HasIndex(a => new { a.RecordId, a.AttemptNo }).IsUnique();
    }
}
