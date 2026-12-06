using Attendance.Application.Interfaces;

namespace Attendance.Api.Workers;

// «hosted service»: decides WHEN sessions open and finalise, not WHAT happens.
// All status rules live in AttendanceService and AttendanceRecord.
public class SessionLifecycleWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IClock _clock;

    public SessionLifecycleWorker(IServiceScopeFactory scopeFactory, IClock clock)
    {
        _scopeFactory = scopeFactory;
        _clock = clock;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // TODO (Noel): loop, create a scope, call IAttendanceService.OpenSessionAsync / FinaliseSessionAsync
        throw new NotImplementedException();
    }

    private Task<IReadOnlyList<long>> FindSessionsToOpenAsync(DateTime now)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    private Task<IReadOnlyList<long>> FindSessionsToFinaliseAsync(DateTime now)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
