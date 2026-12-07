using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.Application.Services;

public class ReportingService : IReportingService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IUserRepository _userRepository;

    public ReportingService(IAttendanceRepository attendanceRepository, IUserRepository userRepository)
    {
        _attendanceRepository = attendanceRepository;
        _userRepository = userRepository;
    }

    public Task<IReadOnlyList<EnrolledModuleDto>> GetEnrolledModulesAsync(long studentUserId)
    {
        // Declared as IReadOnlyList so Task.FromResult gives Task<IReadOnlyList<...>>, not Task<List<...>>.
        IReadOnlyList<EnrolledModuleDto> modules = _userRepository.GetEnrolledOccurrences(studentUserId)
            .Select(o => new EnrolledModuleDto(o.OccurrenceId, o.Module.Code, o.Module.Title, o.AcademicYear, o.Semester))
            .ToList();
        return Task.FromResult(modules);
    }

    public Task<ModuleAttendanceDto> GetModuleAttendanceAsync(long studentUserId, long occurrenceId)
    {
        var records = _attendanceRepository.GetByStudentAndOccurrence(studentUserId, occurrenceId);

        // Diagram alt branch: not enrolled, or no sessions yet.
        if (records.Count == 0)
        {
            return Task.FromResult(ModuleAttendanceDto.Empty());
        }

        var attended = records.Count(r => r.Status is AttendanceStatus.Present or AttendanceStatus.LateArrival or AttendanceStatus.LeftEarly);
        var counted = records.Count(r => r.Status is not (AttendanceStatus.AuthorisedAbsence or AttendanceStatus.NotRecorded));
        var authorisedAbsences = records.Count(r => r.Status == AttendanceStatus.AuthorisedAbsence);

        // Nothing to count yet (only NotRecorded or authorised absences): show "no data", not 0%.
        decimal? percentage = null;
        ComplianceStatus? compliance = null;
        if (counted > 0)
        {
            var exact = CalculatePercentage(records);
            compliance = DetermineCompliance(exact);   // decide on the unrounded value
            percentage = Math.Round(exact, 1);         // round only for display
        }

        var sessions = records
            .Select(r => new SessionAttendanceDto(
                r.SessionId,
                r.Session.StartsAt,
                r.Session.SessionType,
                r.Session.Room.Name,
                r.Status))
            .ToList();

        var dto = new ModuleAttendanceDto(percentage, compliance, attended, counted, authorisedAbsences, sessions);
        return Task.FromResult(dto);
    }

    public decimal CalculatePercentage(IReadOnlyList<AttendanceRecord> records)
    {
        // BR19: late arrivals and early leavers still count as attended.
        var attended = records.Count(r => r.Status is AttendanceStatus.Present or AttendanceStatus.LateArrival or AttendanceStatus.LeftEarly);

        // BR18: authorised absences and unrecorded sessions are left out of the total.
        var counted = records.Count(r => r.Status is not (AttendanceStatus.AuthorisedAbsence or AttendanceStatus.NotRecorded));

        // Caller must check counted > 0 first (GetModuleAttendanceAsync leaves the percentage null then).
        return (decimal)attended / counted * 100;
    }

    public ComplianceStatus DetermineCompliance(decimal percentage)
    {
        return percentage >= 75 ? ComplianceStatus.Compliant : ComplianceStatus.NonCompliant;
    }
}
