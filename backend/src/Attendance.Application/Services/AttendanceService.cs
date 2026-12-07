using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILocationVerificationService _locationVerificationService;
    private readonly IClock _clock;

    public AttendanceService(
        IAttendanceRepository attendanceRepository,
        IUserRepository userRepository,
        ILocationVerificationService locationVerificationService,
        IClock clock)
    {
        _attendanceRepository = attendanceRepository;
        _userRepository = userRepository;
        _locationVerificationService = locationVerificationService;
        _clock = clock;
    }

    public Task OpenSessionAsync(long sessionId)
    {
        // TODO (Noel): see the Automatic Absence sequence diagram
        throw new NotImplementedException();
    }

    public Task<RegistrationResult> RegisterAsync(long studentUserId, long sessionId, Coordinates? position)
    {
        // TODO (Noel): see the Register Attendance sequence diagram. Two attempts maximum.
        throw new NotImplementedException();
    }

    public Task OverrideStatusAsync(long recordId, long actingUserId, AttendanceStatus newStatus, CorrectionReason reason, string? explanation)
    {
        // TODO (Noel): see the Tutor Override sequence diagram. The tutor ownership check sits here.
        throw new NotImplementedException();
    }

    public Task FinaliseSessionAsync(long sessionId)
    {
        // TODO (Noel): see the Automatic Absence sequence diagram
        throw new NotImplementedException();
    }

    public Task<SessionRegisterDto> GetSessionRegisterAsync(long sessionId, long tutorUserId)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
