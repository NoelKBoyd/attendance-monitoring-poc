using Attendance.Application.Dtos;
using Attendance.Application.Exceptions;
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

    // Automatic Absence sequence diagram, opening half (ADR-008): one Not Recorded record per enrolled student.
    // No history rows here: Not Recorded is a temporary non-event (BR18), so the first row is the first real outcome.
    public async Task OpenSessionAsync(long sessionId)
    {
        var session = _attendanceRepository.GetSession(sessionId) ?? throw new SessionMissingException(sessionId);

        // Opening twice must be harmless: the worker can run again before a save lands.
        if (session.OpenedAt != null)
        {
            return;
        }

        var now = _clock.UtcNow;
        var records = _attendanceRepository.GetEnrolledStudentIds(session.OccurrenceId)
            .Select(studentId => new AttendanceRecord(studentId, sessionId, now)) // BR16: starts NotRecorded
            .ToList();

        _attendanceRepository.AddRecords(records);
        session.MarkOpened(now);

        // Records and the OpenedAt stamp commit together, so a crash leaves the session unopened for the next run.
        await _attendanceRepository.SaveChangesAsync();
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

    // Tutor Override sequence diagram. Order: look up, then ownership, then rules, so a tutor
    // from another class learns nothing about the record.
    public async Task OverrideStatusAsync(long recordId, long actingUserId, AttendanceStatus newStatus, CorrectionReason reason, string? explanation)
    {
        var record = _attendanceRepository.GetById(recordId) ?? throw new RecordMissingException(recordId);

        // BR08: only a tutor of this session may change its records.
        if (!_userRepository.IsSessionTutor(actingUserId, record.SessionId))
        {
            throw new NotSessionTutorException(actingUserId, record.SessionId);
        }

        var now = _clock.UtcNow;

        // BR18 and BR21 live in ApplyOverride; the service only translates the domain's exceptions.
        AttendanceHistoryEntry entry;
        try
        {
            entry = record.ApplyOverride(newStatus, reason, explanation, actingUserId, now);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new InvalidChangeException(ex.Message, ex);
        }

        // Status change and history row are saved together or not at all (ADR-009).
        _attendanceRepository.AddHistory(entry);
        await _attendanceRepository.SaveChangesAsync();
    }

    // Automatic Absence sequence diagram (UC006, US022): every Not Recorded entry becomes Absent (BR17, NFR08).
    public async Task FinaliseSessionAsync(long sessionId)
    {
        // Fetched directly, so a session with nothing Not Recorded is still finalised.
        var session = _attendanceRepository.GetSession(sessionId) ?? throw new SessionMissingException(sessionId);

        if (session.FinalisedAt != null)
        {
            return;
        }

        var now = _clock.UtcNow;
        foreach (var record in _attendanceRepository.GetNotRecordedForSession(sessionId))
        {
            var entry = record.FinaliseAsAbsent(now);
            _attendanceRepository.AddHistory(entry);
        }

        // Outside the loop, so it runs even when nothing was Not Recorded (diagram note 2).
        session.MarkFinalised(now);

        // One save: the whole register finalises or none of it does (ADR-009).
        await _attendanceRepository.SaveChangesAsync();
    }

    // Session lookup comes first: a session with no records yet still has a register to show.
    public Task<SessionRegisterDto> GetSessionRegisterAsync(long sessionId, long tutorUserId)
    {
        var session = _attendanceRepository.GetSession(sessionId) ?? throw new SessionMissingException(sessionId);

        if (!_userRepository.IsSessionTutor(tutorUserId, sessionId))
        {
            throw new NotSessionTutorException(tutorUserId, sessionId);
        }

        var rows = _attendanceRepository.GetForSession(sessionId)
            .Select(r => new RegisterRowDto(
                r.RecordId,
                r.Student.DisplayName,
                r.Student.UniversityId,
                r.Status,
                r.Source,
                r.UpdatedAt))
            .ToList();

        var module = session.Occurrence.Module;
        var dto = new SessionRegisterDto(
            session.SessionId,
            module.Code,
            module.Title,
            session.SessionType,
            session.StartsAt,
            session.EndsAt,
            session.Room.Name,
            session.StateAt(_clock.UtcNow), // FinalisationPending, never Finalised, before the worker runs
            rows);

        return Task.FromResult(dto);
    }

    // Correction history (US027), same ownership rule as the override.
    public Task<IReadOnlyList<HistoryEntryDto>> GetHistoryAsync(long recordId, long tutorUserId)
    {
        var record = _attendanceRepository.GetById(recordId) ?? throw new RecordMissingException(recordId);

        if (!_userRepository.IsSessionTutor(tutorUserId, record.SessionId))
        {
            throw new NotSessionTutorException(tutorUserId, record.SessionId);
        }

        IReadOnlyList<HistoryEntryDto> history = _attendanceRepository.GetHistory(recordId)
            .Select(h => new HistoryEntryDto(
                h.ChangeType,
                h.PreviousStatus,
                h.NewStatus,
                h.Reason,
                h.Explanation,
                h.ChangedBy?.DisplayName ?? "System",
                h.ChangedAt))
            .ToList();

        return Task.FromResult(history);
    }

    // Register Attendance screen: which session the student can register for now.
    public Task<IReadOnlyList<OpenSessionDto>> GetOpenSessionsAsync(long studentUserId)
    {
        IReadOnlyList<OpenSessionDto> sessions = _attendanceRepository.GetInProgressForStudent(studentUserId, _clock.UtcNow)
            .Select(r => new OpenSessionDto(
                r.SessionId,
                r.Session.Occurrence.Module.Code,
                r.Session.Occurrence.Module.Title,
                r.Session.SessionType,
                r.Session.StartsAt,
                r.Session.EndsAt,
                r.Session.Room.Name,
                r.Status))
            .ToList();

        return Task.FromResult(sessions);
    }

    public Task<IReadOnlyList<TutorSessionDto>> GetTutorSessionsAsync(long tutorUserId)
    {
        var now = _clock.UtcNow; // read once, so every row is judged at the same moment

        IReadOnlyList<TutorSessionDto> sessions = _userRepository.GetTutoredSessions(tutorUserId)
            .Select(s => new TutorSessionDto(
                s.SessionId,
                s.Occurrence.Module.Code,
                s.SessionType,
                s.StartsAt,
                s.Room.Name,
                s.StateAt(now)))
            .ToList();

        return Task.FromResult(sessions);
    }
}
