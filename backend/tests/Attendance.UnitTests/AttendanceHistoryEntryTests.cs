using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.UnitTests;

// One test per factory method. Each checks that the factory sets the right ChangeType and NewStatus,
// plus the fields that make that kind of entry different from the others.
public class AttendanceHistoryEntryTests
{
    private const long RecordId = 42;
    private const long StudentId = 7;
    private const long TutorId = 3;
    private static readonly DateTime At = new(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ForCreation_SetsCreationTypeStatusAndStudent()
    {
        // Arrange / Act
        var entry = AttendanceHistoryEntry.ForCreation(RecordId, AttendanceStatus.Present, StudentId, At);

        // Assert
        Assert.Equal(ChangeType.Creation, entry.ChangeType);
        Assert.Equal(AttendanceStatus.Present, entry.NewStatus);
        Assert.Null(entry.PreviousStatus);          // nothing existed before creation
        Assert.Equal(StudentId, entry.ChangedByUserId); // design decision: the student made this change
        Assert.Equal(RecordId, entry.RecordId);
        Assert.Equal(At, entry.ChangedAt);
    }

    [Fact]
    public void ForOverride_SetsOverrideTypeStatusesReasonAndTutor()
    {
        // Arrange / Act
        var entry = AttendanceHistoryEntry.ForOverride(RecordId, AttendanceStatus.Absent, AttendanceStatus.AuthorisedAbsence,
            CorrectionReason.Other, "Hospital appointment", TutorId, At);

        // Assert
        Assert.Equal(ChangeType.Override, entry.ChangeType);
        Assert.Equal(AttendanceStatus.AuthorisedAbsence, entry.NewStatus);
        Assert.Equal(AttendanceStatus.Absent, entry.PreviousStatus);
        Assert.Equal(CorrectionReason.Other, entry.Reason);
        Assert.Equal("Hospital appointment", entry.Explanation);
        Assert.Equal(TutorId, entry.ChangedByUserId);
        Assert.Equal(At, entry.ChangedAt);
    }

    [Fact]
    public void ForAutoAbsence_AlwaysSetsAbsentWithNoUser()
    {
        // Arrange / Act
        var entry = AttendanceHistoryEntry.ForAutoAbsence(RecordId, AttendanceStatus.NotRecorded, At);

        // Assert
        Assert.Equal(ChangeType.AutoAbsence, entry.ChangeType);
        Assert.Equal(AttendanceStatus.Absent, entry.NewStatus); // the caller cannot choose any other status
        Assert.Equal(AttendanceStatus.NotRecorded, entry.PreviousStatus);
        Assert.Null(entry.ChangedByUserId);                     // null means "the system did it"
        Assert.Null(entry.Reason);
        Assert.Equal(At, entry.ChangedAt);
    }
}
