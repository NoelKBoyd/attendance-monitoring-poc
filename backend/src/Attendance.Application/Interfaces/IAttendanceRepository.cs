using Attendance.Domain.Entities;

namespace Attendance.Application.Interfaces;

// Reads are synchronous. Only SaveChangesAsync is asynchronous (matches the class diagram).
public interface IAttendanceRepository
{
    AttendanceRecord? GetById(long recordId);
    TeachingSession? GetSession(long sessionId);
    IReadOnlyList<AttendanceRecord> GetForSession(long sessionId);
    AttendanceRecord? GetByStudentAndSession(long studentUserId, long sessionId);
    IReadOnlyList<AttendanceRecord> GetByStudentAndOccurrence(long studentUserId, long occurrenceId);
    IReadOnlyList<AttendanceRecord> GetNotRecordedForSession(long sessionId);
    // The student's records for sessions in progress at "now" (Register Attendance screen)
    IReadOnlyList<AttendanceRecord> GetInProgressForStudent(long studentUserId, DateTime now);
    IReadOnlyList<long> GetEnrolledStudentIds(long occurrenceId);
    void AddRecords(IReadOnlyList<AttendanceRecord> records);
    IReadOnlyList<RegistrationAttempt> GetAttempts(long recordId);
    void AddAttempt(RegistrationAttempt attempt);
    IReadOnlyList<AttendanceHistoryEntry> GetHistory(long recordId);
    void AddHistory(AttendanceHistoryEntry entry);
    // For SessionLifecycleWorker: which sessions need opening or finalising now
    IReadOnlyList<long> GetSessionIdsToOpen(DateTime openBy);
    IReadOnlyList<long> GetSessionIdsToFinalise(DateTime now);
    Task SaveChangesAsync();
}
