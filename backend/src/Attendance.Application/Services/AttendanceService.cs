using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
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

    private const short MaxAttempts = 2;

    public async Task<RegistrationResult> RegisterAsync(long studentUserId, long sessionId, Coordinates? position, VerificationOutcome? locationFailure)
    {
        var now = _clock.UtcNow;
        var record = _attendanceRepository.GetByStudentAndSession(studentUserId, sessionId);
        if (record is null)
        {
            return RegistrationResult.Refused(RefusalReason.RecordMissing);
        }
        if (!record.Session.IsOpenForRegistration(now))
        {
            return RegistrationResult.Refused(RefusalReason.SessionClosed);
        }
        if (record.Status != AttendanceStatus.NotRecorded)
        {
            return RegistrationResult.Refused(RefusalReason.AlreadyRegistered);
        }
        
        var attempts = _attendanceRepository.GetAttempts(record.RecordId);

        if (attempts.Count >= MaxAttempts)
        {
            return RegistrationResult.Refused(RefusalReason.AttemptLimit);
        }

        VerificationOutcome outcome;
        short? distance;

        if (locationFailure.HasValue)
        {
            if (locationFailure.Value != VerificationOutcome.PermissionDenied &&
                locationFailure.Value != VerificationOutcome.PositionUnavailable)
            {
                throw new ArgumentException("Invalid location failure outcome.", nameof(locationFailure));
            }

            outcome = locationFailure.Value;
            distance = null;
        }
        else if (position is null)
        {
            throw new ArgumentException("Position is required when no location failure is provided.", nameof(position));
        }
        else
        {
            var verification = _locationVerificationService.Verify(position, record.Session.Room);
            outcome = verification.Outcome;
            distance = verification.DistanceMetres;
        }

        var attemptNo = (short)(attempts.Count + 1);
        var attempt = new RegistrationAttempt(record.RecordId, attemptNo, outcome, distance, now);
        _attendanceRepository.AddAttempt(attempt);

        if (outcome == VerificationOutcome.InsideRadius)
        {
            var history = record.ApplyRegistration(outcome, now);
            _attendanceRepository.AddHistory(history);
        }

        await _attendanceRepository.SaveChangesAsync();
        return RegistrationResult.Checked(outcome, MaxAttempts - attemptNo);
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
