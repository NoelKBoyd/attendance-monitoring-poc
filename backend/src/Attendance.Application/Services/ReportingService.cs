using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.Application.Services;

public class ReportingService : IReportingService
{
    private readonly IAttendanceRepository _attendanceRepository;

    public ReportingService(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    public Task<ModuleAttendanceDto> GetModuleAttendanceAsync(long studentUserId, long occurrenceId)
    {
        // TODO (Noel): see the View Module Attendance sequence diagram
        throw new NotImplementedException();
    }

    public decimal CalculatePercentage(IReadOnlyList<AttendanceRecord> records)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    public ComplianceStatus DetermineCompliance(decimal percentage)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
