using Attendance.Application.Exceptions;
using Attendance.Application.Services;
using Attendance.Application.Verification;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.UnitTests.Fakes;

namespace Attendance.UnitTests;

// OverrideStatusAsync with fakes (Tutor Override sequence diagram): look up, ownership, rules, one save.
public class OverrideStatusTests
{
    private const long StudentId = 1;
    private const long TutorId = 2;
    private static readonly DateTime Start = new(2026, 12, 7, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = Start.AddHours(2);
    private static readonly DateTime AfterEnd = End.AddMinutes(30);

    private static AttendanceRecord NewRecord()
    {
        var room = new Room("Test Room", 53.3790m, -1.4660m, 50);
        var session = new TeachingSession(occurrenceId: 1, room, SessionType.Lab, Start, End);
        return new AttendanceRecord(StudentId, session, Start.AddMinutes(-30));
    }

    private static AttendanceService NewService(FakeAttendanceRepository repo, bool tutorsSession) =>
        new(repo,
            new FakeUserRepository { TutorsSession = tutorsSession },
            new FakeLocationVerificationService(new VerificationResult(VerificationOutcome.InsideRadius, 0)),
            new FakeClock(AfterEnd));

    [Fact]
    public async Task Override_ByTutor_ChangesStatusAndWritesHistory()
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var service = NewService(repo, tutorsSession: true);

        // Act
        await service.OverrideStatusAsync(record.RecordId, TutorId, AttendanceStatus.LateArrival, CorrectionReason.LateArrival, null);

        // Assert
        Assert.Equal(AttendanceStatus.LateArrival, record.Status);
        Assert.Equal(AttendanceSource.TutorOverride, record.Source);
        var entry = Assert.Single(repo.History);
        Assert.Equal(ChangeType.Override, entry.ChangeType);
        Assert.Equal(AttendanceStatus.NotRecorded, entry.PreviousStatus);
        Assert.Equal(AttendanceStatus.LateArrival, entry.NewStatus);
        Assert.Equal(TutorId, entry.ChangedByUserId);
        Assert.Equal(AfterEnd, entry.ChangedAt);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Override_UnknownRecord_ThrowsRecordMissing()
    {
        // Arrange
        var repo = new FakeAttendanceRepository { Record = NewRecord() };
        var service = NewService(repo, tutorsSession: true);

        // Act and assert
        await Assert.ThrowsAsync<RecordMissingException>(() =>
            service.OverrideStatusAsync(9999, TutorId, AttendanceStatus.Present, CorrectionReason.LateArrival, null));
        Assert.Equal(0, repo.SaveCount);
    }

    [Fact]
    public async Task Override_ByOtherTutor_ThrowsNotSessionTutor()
    {
        // Arrange (BR08)
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var service = NewService(repo, tutorsSession: false);

        // Act and assert
        await Assert.ThrowsAsync<NotSessionTutorException>(() =>
            service.OverrideStatusAsync(record.RecordId, TutorId, AttendanceStatus.Present, CorrectionReason.LateArrival, null));
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Empty(repo.History);
        Assert.Equal(0, repo.SaveCount);
    }

    [Theory]
    [InlineData(AttendanceStatus.NotRecorded, CorrectionReason.LateArrival, null)] // BR18
    [InlineData(AttendanceStatus.Present, CorrectionReason.Other, null)]           // BR21
    [InlineData(AttendanceStatus.Present, CorrectionReason.Other, "   ")]          // BR21
    public async Task Override_BreakingARule_ThrowsInvalidChange(AttendanceStatus newStatus, CorrectionReason reason, string? explanation)
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var service = NewService(repo, tutorsSession: true);

        // Act and assert
        await Assert.ThrowsAsync<InvalidChangeException>(() =>
            service.OverrideStatusAsync(record.RecordId, TutorId, newStatus, reason, explanation));
        Assert.Empty(repo.History);
        Assert.Equal(0, repo.SaveCount);
    }
}
