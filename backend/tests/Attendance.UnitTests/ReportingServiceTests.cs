using Attendance.Application.Services;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.UnitTests.Fakes;

namespace Attendance.UnitTests;

// CalculatePercentage and DetermineCompliance only read Status, so records are built
// with the constructor and the status set with ApplyOverride.
// GetModuleAttendanceAsync is checked by hand (record.Session cannot be set from a test).
public class ReportingServiceTests
{
    private static readonly DateTime At = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    private static ReportingService NewService(FakeUserRepository? users = null) =>
        new(new FakeAttendanceRepository(), users ?? new FakeUserRepository());

    // NotRecorded is the constructor's status; ApplyOverride refuses it as a target.
    private static AttendanceRecord WithStatus(AttendanceStatus status)
    {
        var record = new AttendanceRecord(studentUserId: 1, sessionId: 1, At);
        if (status != AttendanceStatus.NotRecorded)
        {
            record.ApplyOverride(status, CorrectionReason.RegistrationError, null, byUserId: 1, At);
        }
        return record;
    }

    private static List<AttendanceRecord> Records(params AttendanceStatus[] statuses) =>
        statuses.Select(WithStatus).ToList();

    [Theory] // BR19
    [InlineData(AttendanceStatus.Present)]
    [InlineData(AttendanceStatus.LateArrival)]
    [InlineData(AttendanceStatus.LeftEarly)]
    public void CalculatePercentage_AttendedStatuses_CountAsAttended(AttendanceStatus status)
    {
        Assert.Equal(100m, NewService().CalculatePercentage(Records(status)));
    }

    [Fact] // BR18
    public void CalculatePercentage_AuthorisedAbsence_IsLeftOut()
    {
        var records = Records(AttendanceStatus.Present, AttendanceStatus.AuthorisedAbsence);
        Assert.Equal(100m, NewService().CalculatePercentage(records));
    }

    [Fact]
    public void CalculatePercentage_NotRecorded_IsLeftOut()
    {
        var records = Records(AttendanceStatus.Present, AttendanceStatus.NotRecorded);
        Assert.Equal(100m, NewService().CalculatePercentage(records));
    }

    [Fact] // BR14 boundary
    public void ThreePresentOneAbsent_Is75_AndCompliant()
    {
        var service = NewService();
        var percentage = service.CalculatePercentage(Records(
            AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Absent));

        Assert.Equal(75m, percentage);
        Assert.Equal(ComplianceStatus.Compliant, service.DetermineCompliance(percentage));
    }

    [Fact] // BR14 boundary
    public void TwoPresentOneAbsent_Is66Point7_AndNonCompliant()
    {
        var service = NewService();
        var percentage = service.CalculatePercentage(Records(
            AttendanceStatus.Present, AttendanceStatus.Present, AttendanceStatus.Absent));

        Assert.Equal(66.7m, Math.Round(percentage, 1));
        Assert.Equal(ComplianceStatus.NonCompliant, service.DetermineCompliance(percentage));
    }

    [Fact] // the rounding trap: 74.99 would display as 75.0 but is still below the line
    public void DetermineCompliance_JustBelow75_IsNonCompliant()
    {
        Assert.Equal(ComplianceStatus.NonCompliant, NewService().DetermineCompliance(74.99m));
    }

    [Fact]
    public async Task GetEnrolledModules_MapsEachOccurrence()
    {
        var users = new FakeUserRepository();
        users.EnrolledOccurrences.Add(new ModuleOccurrence(new Module("DEMO101", "Demonstration Module"), "2026/27", 1));
        users.EnrolledOccurrences.Add(new ModuleOccurrence(new Module("DEMO202", "Second Module"), "2026/27", 2));

        var modules = await NewService(users).GetEnrolledModulesAsync(studentUserId: 1);

        Assert.Equal(2, modules.Count);
        Assert.Equal("DEMO101", modules[0].ModuleCode);
        Assert.Equal("Demonstration Module", modules[0].ModuleTitle);
        Assert.Equal("DEMO202", modules[1].ModuleCode);
        Assert.Equal((short)2, modules[1].Semester);
    }
}
