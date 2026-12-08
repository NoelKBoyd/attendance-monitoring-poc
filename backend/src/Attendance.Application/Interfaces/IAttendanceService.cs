using Attendance.Application.Dtos;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Interfaces;

public interface IAttendanceService
{
    Task OpenSessionAsync(long sessionId);
    Task<RegistrationResult> RegisterAsync(long studentUserId, long sessionId, Coordinates? position, VerificationOutcome? locationFailure);
    Task OverrideStatusAsync(long recordId, long actingUserId, AttendanceStatus newStatus, CorrectionReason reason, string? explanation);
    Task FinaliseSessionAsync(long sessionId);
    Task<SessionRegisterDto> GetSessionRegisterAsync(long sessionId, long tutorUserId);
    Task<IReadOnlyList<HistoryEntryDto>> GetHistoryAsync(long recordId, long tutorUserId);
    Task<IReadOnlyList<TutorSessionDto>> GetTutorSessionsAsync(long tutorUserId);
    Task<IReadOnlyList<OpenSessionDto>> GetOpenSessionsAsync(long studentUserId);
}
