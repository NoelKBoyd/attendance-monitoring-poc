using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class EnrolmentConfiguration : IEntityTypeConfiguration<Enrolment>
{
    public void Configure(EntityTypeBuilder<Enrolment> builder)
    {
        builder.ToTable("enrolment");
        builder.HasKey(e => new { e.StudentUserId, e.OccurrenceId });
        builder.Property(e => e.StudentUserId).HasColumnName("student_user_id");
        builder.Property(e => e.OccurrenceId).HasColumnName("occurrence_id");

        builder.HasOne<AppUser>().WithMany().HasForeignKey(e => e.StudentUserId);
        builder.HasOne<ModuleOccurrence>().WithMany().HasForeignKey(e => e.OccurrenceId);
    }
}

public class SessionTutorConfiguration : IEntityTypeConfiguration<SessionTutor>
{
    public void Configure(EntityTypeBuilder<SessionTutor> builder)
    {
        builder.ToTable("session_tutor");
        builder.HasKey(t => new { t.SessionId, t.UserId });
        builder.Property(t => t.SessionId).HasColumnName("session_id");
        builder.Property(t => t.UserId).HasColumnName("user_id");

        builder.HasOne<TeachingSession>().WithMany().HasForeignKey(t => t.SessionId);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(t => t.UserId);
    }
}
