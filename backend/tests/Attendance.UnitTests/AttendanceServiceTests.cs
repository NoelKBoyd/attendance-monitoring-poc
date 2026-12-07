using Attendance.Application.Dtos;
using Attendance.Application.Services;
using Attendance.Application.Verification;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;
using Attendance.UnitTests.Fakes;

namespace Attendance.UnitTests;

// RegisterAsync with fakes: the repository is in memory, the clock is frozen,
// and the location check returns a preset result. Each test checks the returned
// result and what was (or was not) added and saved.
public class AttendanceServiceTests
{
    private const long StudentId = 1;
    private static readonly DateTime Start = new(2026, 12, 7, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = Start.AddHours(1);
    private static readonly DateTime During = Start.AddMinutes(10);
    private static readonly DateTime AfterEnd = End.AddMinutes(1);
    private static readonly Coordinates Position = new(53.3790m, -1.4660m);

    private static readonly VerificationResult Inside = new(VerificationOutcome.InsideRadius, 12);
    private static readonly VerificationResult Outside = new(VerificationOutcome.OutsideRadius, 120);

    // Room, session and record built together, so record.Session.Room is set.
    private static AttendanceRecord NewRecord()
    {
        var room = new Room("Test Room", 53.3790m, -1.4660m, 50);
        var session = new TeachingSession(occurrenceId: 1, room, SessionType.Lecture, Start, End);
        return new AttendanceRecord(StudentId, session, Start.AddMinutes(-30));
    }

    // IUserRepository is not used by RegisterAsync, so it is null here.
    private static AttendanceService NewService(FakeAttendanceRepository repo, FakeLocationVerificationService verifier, DateTime now) =>
        new(repo, null!, verifier, new FakeClock(now));

    [Fact]
    public async Task Register_InsideRadius_MarksPresent()
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var verifier = new FakeLocationVerificationService(Inside);
        var service = NewService(repo, verifier, During);

        // Act
        var result = await service.RegisterAsync(StudentId, record.SessionId, Position, null);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(VerificationOutcome.InsideRadius, result.Outcome);
        Assert.Null(result.Reason);
        Assert.Equal(1, result.AttemptsLeft);
        Assert.Equal(AttendanceStatus.Present, record.Status);
        var attempt = Assert.Single(repo.Attempts);
        Assert.Equal((short)1, attempt.AttemptNo);
        Assert.Equal((short)12, attempt.DistanceMetres);
        Assert.Single(repo.History);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Register_OutsideRadius_RecordsAttemptButNotPresent()
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var verifier = new FakeLocationVerificationService(Outside);
        var service = NewService(repo, verifier, During);

        // Act
        var result = await service.RegisterAsync(StudentId, record.SessionId, Position, null);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(VerificationOutcome.OutsideRadius, result.Outcome);
        Assert.Equal(1, result.AttemptsLeft);
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Single(repo.Attempts);
        Assert.Empty(repo.History);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Register_ThirdAttempt_IsRefused()
    {
        // Arrange: two failed attempts already made
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        repo.Attempts.Add(new RegistrationAttempt(record.RecordId, 1, VerificationOutcome.OutsideRadius, 120, During));
        repo.Attempts.Add(new RegistrationAttempt(record.RecordId, 2, VerificationOutcome.OutsideRadius, 110, During));
        var verifier = new FakeLocationVerificationService(Inside);
        var service = NewService(repo, verifier, During);

        // Act
        var result = await service.RegisterAsync(StudentId, record.SessionId, Position, null);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(RefusalReason.AttemptLimit, result.Reason);
        Assert.Equal(0, result.AttemptsLeft);
        Assert.Equal(2, repo.Attempts.Count);
        Assert.Equal(0, verifier.Calls);
        Assert.Equal(0, repo.SaveCount);
    }

    [Fact]
    public async Task Register_AfterSessionEnds_IsRefused()
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var verifier = new FakeLocationVerificationService(Inside);
        var service = NewService(repo, verifier, AfterEnd);

        // Act
        var result = await service.RegisterAsync(StudentId, record.SessionId, Position, null);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(RefusalReason.SessionClosed, result.Reason);
        Assert.Empty(repo.Attempts);
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Equal(0, repo.SaveCount);
    }

    [Fact]
    public async Task Register_PermissionDenied_RecordsAttemptWithoutVerifying()
    {
        // Arrange
        var record = NewRecord();
        var repo = new FakeAttendanceRepository { Record = record };
        var verifier = new FakeLocationVerificationService(Inside);
        var service = NewService(repo, verifier, During);

        // Act
        var result = await service.RegisterAsync(StudentId, record.SessionId, null, VerificationOutcome.PermissionDenied);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(VerificationOutcome.PermissionDenied, result.Outcome);
        Assert.Equal(1, result.AttemptsLeft);
        Assert.Equal(0, verifier.Calls);
        var attempt = Assert.Single(repo.Attempts);
        Assert.Equal(VerificationOutcome.PermissionDenied, attempt.Outcome);
        Assert.Null(attempt.DistanceMetres);
        Assert.Equal(AttendanceStatus.NotRecorded, record.Status);
        Assert.Equal(1, repo.SaveCount);
    }
}
