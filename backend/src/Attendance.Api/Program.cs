using Attendance.Application.Interfaces;
using Attendance.Application.Services;
using Attendance.Application.Verification;
using Attendance.Infrastructure;
using System.Text.Json.Serialization;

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

// Enums travel as names ("OutsideRadius"), not numbers, in both requests and responses.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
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