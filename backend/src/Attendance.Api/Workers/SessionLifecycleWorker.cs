using Attendance.Application.Interfaces;

namespace Attendance.Api.Workers;

// «hosted service»: decides WHEN sessions open and finalise, not WHAT happens.
// All status rules live in AttendanceService and AttendanceRecord.
public class SessionLifecycleWorker : BackgroundService
{
    // How often the worker wakes up, and how early before StartsAt a session is opened
    // (so records exist the moment registration opens).
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan OpenLead = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IClock _clock;
    private readonly ILogger<SessionLifecycleWorker> _logger;

    public SessionLifecycleWorker(IServiceScopeFactory scopeFactory, IClock clock, ILogger<SessionLifecycleWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _clock = clock;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            // An exception that escapes ExecuteAsync stops the whole API (.NET's default),
            // so a database outage during the find queries is logged and retried on the next tick.
            try
            {
                await RunOnceAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Session lifecycle run failed; retrying in {Interval}", Interval);
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync()
    {
        var now = _clock.UtcNow;

        foreach (var sessionId in await FindSessionsToOpenAsync(now))
        {
            await RunForSessionAsync(sessionId, "open", service => service.OpenSessionAsync(sessionId));
        }
        foreach (var sessionId in await FindSessionsToFinaliseAsync(now))
        {
            await RunForSessionAsync(sessionId, "finalise", service => service.FinaliseSessionAsync(sessionId));
        }
    }

    // One scope (so one DbContext) per session: a failed save on one session cannot leak into the next.
    // An exception is logged, not thrown, so one bad session does not stop the worker.
    private async Task RunForSessionAsync(long sessionId, string action, Func<IAttendanceService, Task> work)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            await work(scope.ServiceProvider.GetRequiredService<IAttendanceService>());
            _logger.LogInformation("Session {SessionId}: {Action} done", sessionId, action);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Session {SessionId}: {Action} failed", sessionId, action);
        }
    }

    private Task<IReadOnlyList<long>> FindSessionsToOpenAsync(DateTime now)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IAttendanceRepository>();
        return Task.FromResult(repository.GetSessionIdsToOpen(now + OpenLead));
    }

    private Task<IReadOnlyList<long>> FindSessionsToFinaliseAsync(DateTime now)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IAttendanceRepository>();
        return Task.FromResult(repository.GetSessionIdsToFinalise(now));
    }
}
