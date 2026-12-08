using Attendance.Api.Contracts;
using Attendance.Application.Dtos;
using Attendance.Application.Exceptions;
using Attendance.Application.Interfaces;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.Api.Controllers;

[ApiController]
[Route("api")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    // POST api/sessions/{sessionId}/attendance   (student registers)
    [HttpPost("sessions/{sessionId:long}/attendance")]
    [Authorize(Roles = "Student")] // no token -> 401, wrong role -> 403 (Table 11), handled by the framework
    public async Task<ActionResult<RegistrationResult>> Register(long sessionId, RegisterAttendanceRequest request)
    {
        bool hasCoordinates = request.Latitude.HasValue && request.Longitude.HasValue;
        bool hasError = request.LocationError.HasValue;

        if (hasCoordinates == hasError)
        {
            return BadRequest("Either coordinates or location error must be provided, but not both.");
        }

        VerificationOutcome? failure = request.LocationError switch
        {
            LocationError.Timeout or LocationError.PositionUnavailable => VerificationOutcome.PositionUnavailable,
            LocationError.PermissionDenied => VerificationOutcome.PermissionDenied,
            null => null,
            _ => throw new ArgumentOutOfRangeException(nameof(request.LocationError), request.LocationError, null)
        };

        Coordinates? position = request is { Latitude: decimal lat, Longitude: decimal lon }
            ? new Coordinates(lat, lon)
            : null;

        // "sub" is the user id from the checked token; [Authorize] guarantees it is there.
        var studentUserId = long.Parse(User.FindFirst("sub")!.Value);

        try
        {
            var result = await _attendanceService.RegisterAsync(studentUserId, sessionId, position, failure);
            return Ok(result);
        }
        catch (AttemptConflictException)
        {
            return Conflict();
        }
    }

    // GET api/me/open-sessions   (student's sessions in progress, for the Register Attendance screen)
    [HttpGet("me/open-sessions")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<IReadOnlyList<OpenSessionDto>>> GetMyOpenSessions()
    {
        var studentUserId = long.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _attendanceService.GetOpenSessionsAsync(studentUserId));
    }

    // GET api/me/sessions   (tutor's sessions, so a register can be picked)
    [HttpGet("me/sessions")]
    [Authorize(Roles = "Tutor")]
    public async Task<ActionResult<IReadOnlyList<TutorSessionDto>>> GetMySessions()
    {
        var tutorUserId = long.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _attendanceService.GetTutorSessionsAsync(tutorUserId));
    }

    // GET api/sessions/{sessionId}/register   (tutor views the register)
    [HttpGet("sessions/{sessionId:long}/register")]
    [Authorize(Roles = "Tutor")]
    public async Task<ActionResult<SessionRegisterDto>> GetSessionRegister(long sessionId)
    {
        var tutorUserId = long.Parse(User.FindFirst("sub")!.Value);

        try
        {
            return Ok(await _attendanceService.GetSessionRegisterAsync(sessionId, tutorUserId));
        }
        catch (SessionMissingException)
        {
            return NotFound();
        }
        catch (NotSessionTutorException)
        {
            return Forbid(); // 403: signed in, but not this session's tutor (Table 11)
        }
    }

    // PUT api/attendance/{recordId}/status   (tutor override, returns 204 No Content)
    [HttpPut("attendance/{recordId:long}/status")]
    [Authorize(Roles = "Tutor")]
    public async Task<ActionResult> ChangeStatus(long recordId, ChangeStatusRequest request)
    {
        var tutorUserId = long.Parse(User.FindFirst("sub")!.Value);

        try
        {
            await _attendanceService.OverrideStatusAsync(recordId, tutorUserId, request.NewStatus, request.Reason, request.Explanation);
            return NoContent();
        }
        catch (RecordMissingException)
        {
            return NotFound();
        }
        catch (NotSessionTutorException)
        {
            return Forbid();
        }
        catch (InvalidChangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET api/attendance/{recordId}/history   (correction history, US027)
    [HttpGet("attendance/{recordId:long}/history")]
    [Authorize(Roles = "Tutor")]
    public async Task<ActionResult<IReadOnlyList<HistoryEntryDto>>> GetHistory(long recordId)
    {
        var tutorUserId = long.Parse(User.FindFirst("sub")!.Value);

        try
        {
            return Ok(await _attendanceService.GetHistoryAsync(recordId, tutorUserId));
        }
        catch (RecordMissingException)
        {
            return NotFound();
        }
        catch (NotSessionTutorException)
        {
            return Forbid();
        }
    }
}
