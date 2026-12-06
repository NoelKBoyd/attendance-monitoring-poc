using Attendance.Application.Interfaces;
using Attendance.Application.Services;
using Attendance.Application.Verification;
using Attendance.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Application layer: services and the presence check strategy (ADR-005)
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IReportingService, ReportingService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ILocationVerificationService, LocationVerificationService>();
builder.Services.AddScoped<IPresenceVerificationStrategy, GeofenceStrategy>();
builder.Services.AddSingleton<IClock, SystemClock>();

// Infrastructure layer: database context and repositories
var connectionString = builder.Configuration.GetConnectionString("Attendance")
    ?? throw new InvalidOperationException("Connection string 'Attendance' is missing.");
builder.Services.AddInfrastructure(connectionString);

// TODO (Noel): register SessionLifecycleWorker once ExecuteAsync is written:
// builder.Services.AddHostedService<SessionLifecycleWorker>();
// TODO (Noel): authentication (token) and the SessionOwnershipHandler

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
