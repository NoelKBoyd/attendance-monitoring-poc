using Attendance.Domain.Enums;
using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class TeachingSessionConfiguration : IEntityTypeConfiguration<TeachingSession>
{
    public void Configure(EntityTypeBuilder<TeachingSession> builder)
    {
        builder.ToTable("teaching_session");
        builder.HasKey(s => s.SessionId);
        builder.Property(s => s.SessionId).HasColumnName("session_id");
        builder.Property(s => s.OccurrenceId).HasColumnName("occurrence_id");
        builder.Property(s => s.RoomId).HasColumnName("room_id");
        builder.Property(s => s.SessionType).HasColumnName("session_type_id").HasConversion<long>();
        builder.Property(s => s.StartsAt).HasColumnName("starts_at");
        builder.Property(s => s.EndsAt).HasColumnName("ends_at");
        builder.Property(s => s.OpenedAt).HasColumnName("opened_at");
        builder.Property(s => s.FinalisedAt).HasColumnName("finalised_at");

        builder.HasOne<ModuleOccurrence>().WithMany().HasForeignKey(s => s.OccurrenceId);
        builder.HasOne(s => s.Room).WithMany().HasForeignKey(s => s.RoomId);
        builder.HasOne<LookupRow<SessionType>>().WithMany().HasForeignKey(x => x.SessionType);
    }
}
