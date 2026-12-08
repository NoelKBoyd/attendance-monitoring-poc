using Attendance.Application.Services;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.UnitTests.Fakes;

namespace Attendance.UnitTests;

// OpenSessionAsync and FinaliseSessionAsync with fakes (Automatic Absence sequence diagram, ADR-008).
public class SessionLifecycleTests
{
    private static readonly DateTime Start = new(2026, 12, 7, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = new(2026, 12, 7, 11, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime BeforeStart = Start.AddMinutes(-5);

    private static TeachingSession NewSession() =>
        new(occurrenceId: 1, roomId: 1, SessionType.Lab, Start, End);

    // These two methods use neither the user repository nor the location check.
    private static AttendanceService NewService(FakeAttendanceRepository repo, DateTime now) =>
        new(repo, null!, null!, new FakeClock(now));

    [Fact]
    public async Task Open_CreatesOneNotRecordedRecordPerStudent_WithNoHistory()
    {
        // Arrange
        var session = NewSession();
        var repo = new FakeAttendanceRepository { Session = session };
        repo.EnrolledStudentIds.AddRange(new long[] { 10, 11, 12 });
        var service = NewService(repo, BeforeStart);

        // Act
        await service.OpenSessionAsync(session.SessionId);

        // Assert
        Assert.Equal(3, repo.AddedRecords.Count);
        Assert.All(repo.AddedRecords, r => Assert.Equal(AttendanceStatus.NotRecorded, r.Status));
        Assert.Equal(new long[] { 10, 11, 12 }, repo.AddedRecords.Select(r => r.StudentUserId));
        Assert.Empty(repo.History);
        Assert.Equal(BeforeStart, session.OpenedAt);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Open_AlreadyOpenSession_DoesNothing()
    {
        // Arrange
        var session = NewSession();
        session.MarkOpened(BeforeStart);
        var repo = new FakeAttendanceRepository { Session = session };
        repo.EnrolledStudentIds.AddRange(new long[] { 10, 11 });
        var service = NewService(repo, Start);

        // Act
        await service.OpenSessionAsync(session.SessionId);

        // Assert
        Assert.Empty(repo.AddedRecords);
        Assert.Equal(BeforeStart, session.OpenedAt);
        Assert.Equal(0, repo.SaveCount);
    }

    [Fact]
    public async Task Finalise_TurnsNotRecordedIntoAbsent_WithAutoAbsenceHistory()
    {
        // Arrange
        var session = NewSession();
        session.MarkOpened(BeforeStart);
        var repo = new FakeAttendanceRepository { Session = session };
        repo.NotRecorded.Add(new AttendanceRecord(10, session, BeforeStart));
        repo.NotRecorded.Add(new AttendanceRecord(11, session, BeforeStart));
        var service = NewService(repo, End);

        // Act
        await service.FinaliseSessionAsync(session.SessionId);

        // Assert
        Assert.All(repo.NotRecorded, r =>
        {
            Assert.Equal(AttendanceStatus.Absent, r.Status);
            Assert.Equal(AttendanceSource.SystemAutoAbsence, r.Source);
        });
        Assert.Equal(2, repo.History.Count);
        Assert.All(repo.History, h =>
        {
            Assert.Equal(ChangeType.AutoAbsence, h.ChangeType);
            Assert.Null(h.ChangedByUserId);
            Assert.Equal(End, h.ChangedAt);
        });
        Assert.Equal(End, session.FinalisedAt);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Finalise_NothingNotRecorded_StillFinalisesSession()
    {
        // Arrange
        var session = NewSession();
        session.MarkOpened(BeforeStart);
        var repo = new FakeAttendanceRepository { Session = session };
        var service = NewService(repo, End);

        // Act
        await service.FinaliseSessionAsync(session.SessionId);

        // Assert
        Assert.Equal(SessionState.Finalised, session.StateAt(End));
        Assert.Empty(repo.History);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Finalise_AlreadyFinalisedSession_DoesNothing()
    {
        // Arrange
        var session = NewSession();
        session.MarkOpened(BeforeStart);
        session.MarkFinalised(End);
        var repo = new FakeAttendanceRepository { Session = session };
        var service = NewService(repo, End.AddMinutes(1));

        // Act
        await service.FinaliseSessionAsync(session.SessionId);

        // Assert
        Assert.Equal(End, session.FinalisedAt);
        Assert.Empty(repo.History);
        Assert.Equal(0, repo.SaveCount);
    }

    [Fact]
    public void MarkOpened_Twice_Throws()
    {
        // Arrange
        var session = NewSession();
        session.MarkOpened(BeforeStart);

        // Act and assert
        Assert.Throws<InvalidOperationException>(() => session.MarkOpened(Start));
    }
}
