using Attendance.Application.Exceptions;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Attendance.Infrastructure.Persistence;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AttendanceDbContext _db;

    public AttendanceRepository(AttendanceDbContext db)
    {
        _db = db;
    }

    // TODO (Noel): remaining method bodies below
    public AttendanceRecord? GetById(long recordId)
    {
        // No Include: the override only needs record.SessionId, which is a plain column.
        return _db.AttendanceRecords.FirstOrDefault(r => r.RecordId == recordId);
    }
    public TeachingSession? GetSession(long sessionId)
    {
        return _db.TeachingSessions
            .Include(s => s.Room)
            .Include(s => s.Occurrence)
            .ThenInclude(o => o.Module)
            .FirstOrDefault(s => s.SessionId == sessionId);
    }
    public IReadOnlyList<AttendanceRecord> GetForSession(long sessionId)
    {
        // Alphabetical, so a tutor can find a name quickly.
        return _db.AttendanceRecords
            .Include(r => r.Student)
            .Where(r => r.SessionId == sessionId)
            .OrderBy(r => r.Student.DisplayName)
            .ToList();
    }
    public AttendanceRecord? GetByStudentAndSession(long studentUserId, long sessionId)
    {
        return _db.AttendanceRecords
            .Include(r => r.Session)
            .ThenInclude(s => s.Room)
            .FirstOrDefault(r => r.StudentUserId == studentUserId && r.SessionId == sessionId);
    }
    public IReadOnlyList<AttendanceRecord> GetByStudentAndOccurrence(long studentUserId, long occurrenceId)
    {
        return _db.AttendanceRecords
            .Include(r => r.Session)
            .ThenInclude(s => s.Room)
            .Where(r => r.StudentUserId == studentUserId && r.Session.OccurrenceId == occurrenceId)
            .OrderByDescending(r => r.Session.StartsAt)
            .ToList();
    }
    public IReadOnlyList<AttendanceRecord> GetNotRecordedForSession(long sessionId)
    {
        return _db.AttendanceRecords
            .Where(r => r.SessionId == sessionId && r.Status == AttendanceStatus.NotRecorded)
            .ToList();
    }
    // Same window as StateAt's InProgress: started, not yet ended.
    public IReadOnlyList<AttendanceRecord> GetInProgressForStudent(long studentUserId, DateTime now)
    {
        return _db.AttendanceRecords
            .Include(r => r.Session)
            .ThenInclude(s => s.Room)
            .Include(r => r.Session)
            .ThenInclude(s => s.Occurrence)
            .ThenInclude(o => o.Module)
            .Where(r => r.StudentUserId == studentUserId && r.Session.StartsAt <= now && r.Session.EndsAt > now)
            .OrderBy(r => r.Session.StartsAt)
            .ToList();
    }
    public IReadOnlyList<long> GetEnrolledStudentIds(long occurrenceId)
    {
        return _db.Enrolments
            .Where(e => e.OccurrenceId == occurrenceId)
            .Select(e => e.StudentUserId)
            .ToList();
    }
    public void AddRecords(IReadOnlyList<AttendanceRecord> records) => _db.AttendanceRecords.AddRange(records);

    // Ids only: the worker just needs to know which sessions to hand to the service.
    public IReadOnlyList<long> GetSessionIdsToOpen(DateTime openBy)
    {
        return _db.TeachingSessions
            .Where(s => s.OpenedAt == null && s.StartsAt <= openBy)
            .OrderBy(s => s.StartsAt)
            .Select(s => s.SessionId)
            .ToList();
    }
    // EndsAt <= now matches StateAt: at exactly EndsAt the session is FinalisationPending.
    public IReadOnlyList<long> GetSessionIdsToFinalise(DateTime now)
    {
        return _db.TeachingSessions
            .Where(s => s.OpenedAt != null && s.FinalisedAt == null && s.EndsAt <= now)
            .OrderBy(s => s.EndsAt)
            .Select(s => s.SessionId)
            .ToList();
    }
    public IReadOnlyList<RegistrationAttempt> GetAttempts(long recordId)
    {
        return _db.RegistrationAttempts.Where(a => a.RecordId == recordId).ToList();
    }

    public void AddAttempt(RegistrationAttempt attempt) => _db.RegistrationAttempts.Add(attempt);

    public IReadOnlyList<AttendanceHistoryEntry> GetHistory(long recordId)
    {
        // ChangedBy stays null for automatic absence (no user made the change).
        return _db.AttendanceHistory
            .Include(h => h.ChangedBy)
            .Where(h => h.RecordId == recordId)
            .OrderBy(h => h.ChangedAt)
            .ToList();
    }
    public void AddHistory(AttendanceHistoryEntry entry) => _db.AttendanceHistory.Add(entry);
    public async Task SaveChangesAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
        }
        // Only a unique-index clash (e.g. two quick taps saving the same attempt) is a conflict;
        // any other database error stays a 500.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new AttemptConflictException(ex);
        }
    }
}
