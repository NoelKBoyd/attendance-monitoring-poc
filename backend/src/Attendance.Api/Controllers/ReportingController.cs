using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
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
    [HttpGet("occurrences/{occurrenceId:long}/attendance")]
    public Task<ActionResult<ModuleAttendanceDto>> GetModuleAttendance(long occurrenceId)
    {
        // TODO (Noel): student id from the token
        throw new NotImplementedException();
    }
}
