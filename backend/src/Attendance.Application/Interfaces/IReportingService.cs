using Attendance.Application.Dtos;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.Application.Interfaces;

public interface IReportingService
{
    Task<ModuleAttendanceDto> GetModuleAttendanceAsync(long studentUserId, long occurrenceId);
    Task<IReadOnlyList<EnrolledModuleDto>> GetEnrolledModulesAsync(long studentUserId);
    decimal CalculatePercentage(IReadOnlyList<AttendanceRecord> records);
    ComplianceStatus DetermineCompliance(decimal percentage);
}
