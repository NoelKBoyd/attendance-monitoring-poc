using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;

namespace Attendance.Infrastructure.Persistence;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AttendanceDbContext _db;

    public AttendanceRepository(AttendanceDbContext db)
    {
        _db = db;
    }

    // TODO (Noel): every method body below
    public AttendanceRecord? GetById(long recordId) => throw new NotImplementedException();
    public AttendanceRecord? GetByStudentAndSession(long studentUserId, long sessionId) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceRecord> GetByStudentAndOccurrence(long studentUserId, long occurrenceId) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceRecord> GetNotRecordedForSession(long sessionId) => throw new NotImplementedException();
    public IReadOnlyList<long> GetEnrolledStudentIds(long occurrenceId) => throw new NotImplementedException();
    public void AddRecords(IReadOnlyList<AttendanceRecord> records) => throw new NotImplementedException();
    public IReadOnlyList<RegistrationAttempt> GetAttempts(long recordId) => throw new NotImplementedException();
    public void AddAttempt(RegistrationAttempt attempt) => throw new NotImplementedException();
    public IReadOnlyList<AttendanceHistoryEntry> GetHistory(long recordId) => throw new NotImplementedException();
    public void AddHistory(AttendanceHistoryEntry entry) => throw new NotImplementedException();
    public Task SaveChangesAsync() => throw new NotImplementedException();
}
