using Attendance.Domain.Enums;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Persistence.Configurations;

// The six seeded lookup tables. Each is filled from its enumeration, so the ids always match the enum values.
public static class LookupTables
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        AddLookupTable<AttendanceStatus>(modelBuilder, "status", "status_id", "status");
        AddLookupTable<AttendanceSource>(modelBuilder, "source", "source_id", "source");
        AddLookupTable<ChangeType>(modelBuilder, "change_type", "change_type_id", "change_type");
        AddLookupTable<VerificationOutcome>(modelBuilder, "outcome", "outcome_id", "outcome");
        AddLookupTable<SessionType>(modelBuilder, "session_type", "session_type_id", "session_type");
        AddLookupTable<CorrectionReason>(modelBuilder, "reason", "reason_id", "reason");
    }

    private static void AddLookupTable<TEnum>(ModelBuilder modelBuilder, string tableName, string idColumn, string nameColumn)
        where TEnum : struct, Enum
    {
        var table = modelBuilder.Entity<LookupRow<TEnum>>();
        table.ToTable(tableName);
        table.HasKey(row => row.Id);
        table.Property(row => row.Id).HasColumnName(idColumn).HasConversion<long>().ValueGeneratedNever();
        table.Property(row => row.Name).HasColumnName(nameColumn);
        table.HasIndex(row => row.Name).IsUnique();

        var rows = Enum.GetValues<TEnum>()
            .Select(value => new LookupRow<TEnum> { Id = value, Name = value.ToString() });
        table.HasData(rows);
    }
}
