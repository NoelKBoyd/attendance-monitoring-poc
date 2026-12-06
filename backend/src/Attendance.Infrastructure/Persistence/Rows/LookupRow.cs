namespace Attendance.Infrastructure.Persistence.Rows;

// One row of a seeded lookup table (status, source, change_type, outcome, session_type, reason).
// Persistence only: the Domain uses the matching enumeration instead.
// The id is the enum itself (stored as bigint), so foreign keys from enum properties line up.
public class LookupRow<TEnum> where TEnum : struct, Enum
{
    public TEnum Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
