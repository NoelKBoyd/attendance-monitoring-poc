using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;

namespace Attendance.UnitTests.Fakes;

// In-memory stand-in for the database. Tests set Record (and pre-load Attempts),
// then check what the service added and how many times it saved.
// Only the methods RegisterAsync uses are implemented; anything else fails loudly.
public class FakeAttendanceRepository : IAttendanceRepository
{
    public AttendanceRecord? Record { get; set; }
    public List<RegistrationAttempt> Attempts { get; } = new();
    public List<AttendanceHistoryEntry> History { get; } = new();
    public int SaveCount { get; private set; }

    public AttendanceRecord? GetByStudentAndSession(long studentUserId, long sessionId) =>
        Record is not null && Record.StudentUserId == studentUserId && Record.SessionId == sessionId
            ? Record
            : null;

    // Filters by recordId like the real repository, so passing the wrong id is caught.
    public IReadOnlyList<RegistrationAttempt> GetAttempts(long recordId) =>
        Attempts.Where(a => a.RecordId == recordId).ToList();

    public void AddAttempt(RegistrationAttempt attempt) => Attempts.Add(attempt);

    public void AddHistory(AttendanceHistoryEntry entry) => History.Add(entry);

    public Task SaveChangesAsync()
    {
        SaveCount++;
        return Task.CompletedTask;
    }

    // For OpenSessionAsync and FinaliseSessionAsync: tests set Session, NotRecorded and EnrolledStudentIds.
    public TeachingSession? Session { get; set; }
    public List<AttendanceRecord> NotRecorded { get; } = new();
    public List<long> EnrolledStudentIds { get; } = new();
    public List<AttendanceRecord> AddedRecords { get; } = new();

    public TeachingSession? GetSession(long sessionId) => Session;
    public IReadOnlyList<AttendanceRecord> GetNotRecordedForSession(long sessionId) => NotRecorded;
    public IReadOnlyList<long> GetEnrolledStudentIds(long occurrenceId) => EnrolledStudentIds;
    public void AddRecords(IReadOnlyList<AttendanceRecord> records) => AddedRecords.AddRange(records);
    public IReadOnlyList<long> GetSessionIdsToOpen(DateTime openBy) => throw new NotImplementedException();
    public IReadOnlyList<long> GetSessionIdsToFinalise(DateTime now) => throw new NotImplementedException();

    public AttendanceRecord? GetById(long recordId) =>
        Record is not null && Record.RecordId == recordId ? Record : null;
    public IReadOnlyList<AttendanceRecord> GetForSession(long sessionId) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceRecord> GetByStudentAndOccurrence(long studentUserId, long occurrenceId) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceHistoryEntry> GetHistory(long recordId) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceRecord> GetInProgressForStudent(long studentUserId, DateTime now) => throw new NotImplementedException();
}
