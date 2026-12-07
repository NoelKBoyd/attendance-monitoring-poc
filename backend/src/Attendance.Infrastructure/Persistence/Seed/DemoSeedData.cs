using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Infrastructure.Persistence.Rows;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Persistence.Seed;

// Demo data for running and recording the proof of concept. Not for real use.
//
// Every demo user's password is: DemoPass1!
// The hash below was made with ASP.NET Core's PasswordHasher (Microsoft.Extensions.Identity.Core),
// so login must verify with the same hasher, or this hash must be regenerated.
//
// Anonymous objects are used because the entities have private setters and no public constructors.
// Attendance record and history ids start at 1001 so seeded rows are easy to tell apart from rows the app creates.
public static class DemoSeedData
{
    private const string DemoPasswordHash =
        "AQAAAAIAAYagAAAAEK/JrPqr12FFtDHxQ2mdkTU//jbxvl78oseBGD5FG7gQGI/R7jcr9Te3kSWLXLxbzg==";

    private static readonly DateTime CreatedAt = new(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc);

    // Ids, named so the links below are readable
    private const long StudentRoleId = 1, TutorRoleId = 2;
    private const long AliceId = 1, BenId = 2, TutorTaylorId = 3;
    private const long ModuleId = 1, OccurrenceId = 1, RoomId = 1;
    private const long PastSessionId = 1, DemoSessionId = 2, FutureSessionId = 3;

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new { RoleId = StudentRoleId, Name = "Student" },
            new { RoleId = TutorRoleId, Name = "Tutor" });

        modelBuilder.Entity<AppUser>().HasData(
            new { UserId = AliceId, UniversityId = "S1000001", DisplayName = "Alice Student", PasswordHash = DemoPasswordHash, CreatedAt },
            new { UserId = BenId, UniversityId = "S1000002", DisplayName = "Ben Student", PasswordHash = DemoPasswordHash, CreatedAt },
            new { UserId = TutorTaylorId, UniversityId = "T2000001", DisplayName = "Taylor Tutor", PasswordHash = DemoPasswordHash, CreatedAt });

        modelBuilder.SharedTypeEntity<Dictionary<string, object>>("user_role").HasData(
            new Dictionary<string, object> { ["user_id"] = AliceId, ["role_id"] = StudentRoleId },
            new Dictionary<string, object> { ["user_id"] = BenId, ["role_id"] = StudentRoleId },
            new Dictionary<string, object> { ["user_id"] = TutorTaylorId, ["role_id"] = TutorRoleId });

        modelBuilder.Entity<Module>().HasData(
            new { ModuleId, Code = "DEMO101", Title = "Demonstration Module" });

        modelBuilder.Entity<ModuleOccurrence>().HasData(
            new { OccurrenceId, ModuleId, AcademicYear = "2026/27", Semester = (short)1 });

        modelBuilder.Entity<Enrolment>().HasData(
            new Enrolment { StudentUserId = AliceId, OccurrenceId = OccurrenceId },
            new Enrolment { StudentUserId = BenId, OccurrenceId = OccurrenceId });

        // Change Latitude and Longitude to where you are to test "inside radius" at home.
        modelBuilder.Entity<Room>().HasData(
            new { RoomId, Name = "Demo Room 1", Latitude = 53.3790m, Longitude = -1.4660m, RadiusMetres = (short)50 });

        modelBuilder.Entity<TeachingSession>().HasData(
            // Finished, already finalised: shows on the module attendance view
            new
            {
                SessionId = PastSessionId, OccurrenceId, RoomId, SessionType = SessionType.Lecture,
                StartsAt = Utc(2026, 12, 1, 9), EndsAt = Utc(2026, 12, 1, 11),
                OpenedAt = (DateTime?)Utc(2026, 12, 1, 9), FinalisedAt = (DateTime?)Utc(2026, 12, 1, 11)
            },
            // Deliberately long so it is "in progress" whenever you demo, up to the deadline
            new
            {
                SessionId = DemoSessionId, OccurrenceId, RoomId, SessionType = SessionType.Lab,
                StartsAt = Utc(2026, 12, 7, 0), EndsAt = Utc(2026, 12, 18, 0),
                OpenedAt = (DateTime?)Utc(2026, 12, 7, 0), FinalisedAt = (DateTime?)null
            },
            // After the deadline: stays "upcoming"
            new
            {
                SessionId = FutureSessionId, OccurrenceId, RoomId, SessionType = SessionType.Seminar,
                StartsAt = Utc(2027, 1, 12, 9), EndsAt = Utc(2027, 1, 12, 11),
                OpenedAt = (DateTime?)null, FinalisedAt = (DateTime?)null
            });

        modelBuilder.Entity<SessionTutor>().HasData(
            new SessionTutor { SessionId = PastSessionId, UserId = TutorTaylorId },
            new SessionTutor { SessionId = DemoSessionId, UserId = TutorTaylorId },
            new SessionTutor { SessionId = FutureSessionId, UserId = TutorTaylorId });

        modelBuilder.Entity<AttendanceRecord>().HasData(
            // Past session: Alice registered, Ben was auto-absent
            new { RecordId = 1001L, StudentUserId = AliceId, SessionId = PastSessionId, Status = AttendanceStatus.Present,
                  Source = AttendanceSource.StudentRegistration, CreatedAt = Utc(2026, 12, 1, 9), UpdatedAt = Utc(2026, 12, 1, 9) },
            new { RecordId = 1002L, StudentUserId = BenId, SessionId = PastSessionId, Status = AttendanceStatus.Absent,
                  Source = AttendanceSource.SystemAutoAbsence, CreatedAt = Utc(2026, 12, 1, 9), UpdatedAt = Utc(2026, 12, 1, 11) },
            // Demo session: both NotRecorded, ready to register against
            new { RecordId = 1003L, StudentUserId = AliceId, SessionId = DemoSessionId, Status = AttendanceStatus.NotRecorded,
                  Source = AttendanceSource.SystemAutoAbsence, CreatedAt = Utc(2026, 12, 7, 0), UpdatedAt = Utc(2026, 12, 7, 0) },
            new { RecordId = 1004L, StudentUserId = BenId, SessionId = DemoSessionId, Status = AttendanceStatus.NotRecorded,
                  Source = AttendanceSource.SystemAutoAbsence, CreatedAt = Utc(2026, 12, 7, 0), UpdatedAt = Utc(2026, 12, 7, 0) });

        // History for the past session, so the correction history screen has something to show
        modelBuilder.Entity<AttendanceHistoryEntry>().HasData(
            new { HistoryId = 1001L, RecordId = 1001L, ChangeType = ChangeType.Creation, PreviousStatus = (AttendanceStatus?)null,
                  NewStatus = AttendanceStatus.Present, Reason = (CorrectionReason?)null, Explanation = (string?)null,
                  ChangedByUserId = (long?)AliceId, ChangedAt = Utc(2026, 12, 1, 9) },
            new { HistoryId = 1002L, RecordId = 1002L, ChangeType = ChangeType.AutoAbsence, PreviousStatus = (AttendanceStatus?)AttendanceStatus.NotRecorded,
                  NewStatus = AttendanceStatus.Absent, Reason = (CorrectionReason?)null, Explanation = (string?)null,
                  ChangedByUserId = (long?)null, ChangedAt = Utc(2026, 12, 1, 11) });
    }

    private static DateTime Utc(int year, int month, int day, int hour) => new(year, month, day, hour, 0, 0, DateTimeKind.Utc);
}
