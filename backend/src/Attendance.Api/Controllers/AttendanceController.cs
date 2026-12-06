using Attendance.Api.Contracts;
using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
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
    public Task<ActionResult<RegistrationResult>> Register(long sessionId, RegisterAttendanceRequest request)
    {
        // TODO (Noel): student id from the token, never the request body
        throw new NotImplementedException();
    }

    // GET api/sessions/{sessionId}/register   (tutor views the register)
    [HttpGet("sessions/{sessionId:long}/register")]
    public Task<ActionResult<SessionRegisterDto>> GetSessionRegister(long sessionId)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    // PUT api/attendance/{recordId}/status   (tutor override, returns 204 No Content)
    [HttpPut("attendance/{recordId:long}/status")]
    public Task<ActionResult> ChangeStatus(long recordId, ChangeStatusRequest request)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    // GET api/attendance/{recordId}/history   (correction history, US027)
    [HttpGet("attendance/{recordId:long}/history")]
    public Task<ActionResult<IReadOnlyList<AttendanceHistoryEntry>>> GetHistory(long recordId)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
