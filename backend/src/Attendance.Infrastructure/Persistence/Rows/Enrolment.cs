namespace Attendance.Infrastructure.Persistence.Rows;

// The "enrolled on" link between AppUser and ModuleOccurrence (enrolment table). Persistence only.
public class Enrolment
{
    public long StudentUserId { get; set; }
    public long OccurrenceId { get; set; }
}
