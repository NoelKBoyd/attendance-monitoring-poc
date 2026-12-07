using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.UnitTests;

// One test per rule. Each action uses a later time than the constructor (Later / EvenLater),
// so the tests can tell that UpdatedAt really changed and CreatedAt did not.
public class AttendanceRecordTests
{
    private const long StudentId = 7;
    private const long SessionId = 12;
    private const long TutorId = 3;
    private static readonly DateTime At = new(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Later = At.AddMinutes(5);
    private static readonly DateTime EvenLater = At.AddHours(2);

    private static AttendanceRecord NewRecord() => new(StudentId, SessionId, At);

    [Fact]
    public void Constructor_StartsAtNotRecorded()
    {
        // Arrange / Act
        var record = new AttendanceRecord(StudentId, SessionId, At);

        // Assert
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Equal(AttendanceSource.SystemAutoAbsence, record.Source);
        Assert.Equal(StudentId, record.StudentUserId);
        Assert.Equal(SessionId, record.SessionId);
        Assert.Equal(At, record.CreatedAt);
        Assert.Equal(At, record.UpdatedAt);
    }

    [Fact]
    public void Constructor_UnspecifiedTime_Throws()
    {
        // Arrange: same clock time as At, but with no Kind, which the database would reject
        var unspecified = new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Unspecified);

        // Act / Assert
        var ex = Assert.Throws<ArgumentException>(() => new AttendanceRecord(StudentId, SessionId, unspecified));
        Assert.Equal("createdAt", ex.ParamName);
    }

    // ---------- ApplyRegistration (BR17) ----------

    [Fact]
    public void ApplyRegistration_InsideRadius_SetsPresentAndReturnsCreationEntry()
    {
        // Arrange
        var record = NewRecord();

        // Act
        var entry = record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Assert: the record
        Assert.Equal(AttendanceStatus.Present, record.Status);
        Assert.Equal(AttendanceSource.StudentRegistration, record.Source);
        Assert.Equal(Later, record.UpdatedAt);
        Assert.Equal(At, record.CreatedAt);              // creation time never moves

        // Assert: the history entry
        Assert.Equal(ChangeType.Creation, entry.ChangeType);
        Assert.Equal(AttendanceStatus.Present, entry.NewStatus);
        Assert.Equal(StudentId, entry.ChangedByUserId);  // design decision: the student made this change
        Assert.Equal(Later, entry.ChangedAt);
    }

    [Theory]
    [InlineData(VerificationOutcome.OutsideRadius)]
    [InlineData(VerificationOutcome.PermissionDenied)]
    [InlineData(VerificationOutcome.PositionUnavailable)]
    public void ApplyRegistration_NotInsideRadius_ThrowsAndLeavesRecordUnchanged(VerificationOutcome outcome)
    {
        // Arrange
        var record = NewRecord();

        // Act / Assert
        Assert.Throws<ArgumentException>(() => record.ApplyRegistration(outcome, Later));
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Equal(At, record.UpdatedAt);
    }

    [Fact]
    public void ApplyRegistration_WhenAlreadyRecorded_Throws()
    {
        // Arrange: a first registration has already succeeded
        var record = NewRecord();
        record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => record.ApplyRegistration(VerificationOutcome.InsideRadius, EvenLater));
        Assert.Equal(Later, record.UpdatedAt);           // the failed second attempt changed nothing
    }

    // ---------- ApplyOverride (BR18) ----------

    [Fact]
    public void ApplyOverride_Valid_ChangesStatusAndEntryHoldsPreviousStatus()
    {
        // Arrange: the student registered, then the tutor corrects it to LateArrival
        var record = NewRecord();
        record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Act
        var entry = record.ApplyOverride(AttendanceStatus.LateArrival, CorrectionReason.LateArrival, null, TutorId, EvenLater);

        // Assert: the record
        Assert.Equal(AttendanceStatus.LateArrival, record.Status);
        Assert.Equal(AttendanceSource.TutorOverride, record.Source);
        Assert.Equal(EvenLater, record.UpdatedAt);

        // Assert: the history entry
        Assert.Equal(ChangeType.Override, entry.ChangeType);
        Assert.Equal(AttendanceStatus.Present, entry.PreviousStatus); // saved before Status was overwritten
        Assert.Equal(AttendanceStatus.LateArrival, entry.NewStatus);
        Assert.Equal(CorrectionReason.LateArrival, entry.Reason);
        Assert.Equal(TutorId, entry.ChangedByUserId);
        Assert.Equal(EvenLater, entry.ChangedAt);
    }

    [Fact]
    public void ApplyOverride_ToNotRecorded_Throws()
    {
        // Arrange
        var record = NewRecord();
        record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Act / Assert
        Assert.Throws<ArgumentException>(() =>
            record.ApplyOverride(AttendanceStatus.NotRecorded, CorrectionReason.RegistrationError, null, TutorId, EvenLater));
        Assert.Equal(AttendanceStatus.Present, record.Status);
    }

    [Fact]
    public void ApplyOverride_ToSameStatus_ThrowsAndLeavesRecordUnchanged()
    {
        // Arrange: the record is already Present
        var record = NewRecord();
        record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Act / Assert: Present to Present is not a correction
        Assert.Throws<InvalidOperationException>(() =>
            record.ApplyOverride(AttendanceStatus.Present, CorrectionReason.RegistrationError, null, TutorId, EvenLater));
        Assert.Equal(AttendanceStatus.Present, record.Status);
        Assert.Equal(AttendanceSource.StudentRegistration, record.Source);
        Assert.Equal(Later, record.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ApplyOverride_OtherWithoutExplanation_Throws(string? explanation)
    {
        // Arrange
        var record = NewRecord();

        // Act / Assert
        Assert.Throws<ArgumentException>(() =>
            record.ApplyOverride(AttendanceStatus.AuthorisedAbsence, CorrectionReason.Other, explanation, TutorId, EvenLater));
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
    }

    [Fact]
    public void ApplyOverride_OtherWithExplanation_KeepsExplanation()
    {
        // Arrange
        var record = NewRecord();

        // Act
        var entry = record.ApplyOverride(AttendanceStatus.AuthorisedAbsence, CorrectionReason.Other, "Hospital appointment", TutorId, EvenLater);

        // Assert
        Assert.Equal(AttendanceStatus.AuthorisedAbsence, record.Status);
        Assert.Equal("Hospital appointment", entry.Explanation);
    }

    // ---------- FinaliseAsAbsent ----------

    [Fact]
    public void FinaliseAsAbsent_FromNotRecorded_SetsAbsentWithSystemSource()
    {
        // Arrange
        var record = NewRecord();

        // Act
        var entry = record.FinaliseAsAbsent(EvenLater);

        // Assert: the record
        Assert.Equal(AttendanceStatus.Absent, record.Status);
        Assert.Equal(AttendanceSource.SystemAutoAbsence, record.Source);
        Assert.Equal(EvenLater, record.UpdatedAt);

        // Assert: the history entry
        Assert.Equal(ChangeType.AutoAbsence, entry.ChangeType);
        Assert.Equal(AttendanceStatus.NotRecorded, entry.PreviousStatus);
        Assert.Equal(AttendanceStatus.Absent, entry.NewStatus);
        Assert.Null(entry.ChangedByUserId);              // null means "the system did it"
    }

    [Fact]
    public void FinaliseAsAbsent_WhenAlreadyPresent_ThrowsAndKeepsPresent()
    {
        // Arrange
        var record = NewRecord();
        record.ApplyRegistration(VerificationOutcome.InsideRadius, Later);

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => record.FinaliseAsAbsent(EvenLater));
        Assert.Equal(AttendanceStatus.Present, record.Status); // a real status is never overwritten
        Assert.Equal(AttendanceSource.StudentRegistration, record.Source);
    }
}
