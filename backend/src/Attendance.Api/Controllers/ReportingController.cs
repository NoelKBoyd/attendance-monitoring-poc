using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.Api.Controllers;

[ApiController]
[Route("api")]
public class ReportingController : ControllerBase
{
    private readonly IReportingService _reportingService;

    public ReportingController(IReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    // GET api/occurrences/{occurrenceId}/attendance   (student's own module attendance)
    // A student who is not enrolled gets the empty result: the query only returns their own records.
    [HttpGet("occurrences/{occurrenceId:long}/attendance")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<ModuleAttendanceDto>> GetModuleAttendance(long occurrenceId)
    {
        // "sub" is the user id from the checked token; [Authorize] guarantees it is there.
        var studentUserId = long.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _reportingService.GetModuleAttendanceAsync(studentUserId, occurrenceId));
    }

    // GET api/me/occurrences   (the caller's own modules, for the module picker)
    // "me" makes it clear the list is always the caller's own, never someone else's.
    [HttpGet("me/occurrences")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<IReadOnlyList<EnrolledModuleDto>>> GetMyOccurrences()
    {
        var studentUserId = long.Parse(User.FindFirst("sub")!.Value);
        return Ok(await _reportingService.GetEnrolledModulesAsync(studentUserId));
    }
}
