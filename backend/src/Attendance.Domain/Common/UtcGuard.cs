namespace Attendance.Domain.Common;

// The database stores every time as timestamptz and rejects any DateTime whose Kind is not Utc,
// so the domain refuses Local and Unspecified times where they come in rather than at SaveChanges.
internal static class UtcGuard
{
    public static DateTime EnsureUtc(DateTime value, string paramName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException($"Time must be UTC, but its Kind was {value.Kind}.", paramName);
        }
        return value;
    }
}
