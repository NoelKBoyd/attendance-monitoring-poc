using Attendance.Application.Interfaces;
using Attendance.Application.Services;
using Attendance.Application.Verification;
using Attendance.Infrastructure;
using System.Text.Json.Serialization;
using System.Text;
using Attendance.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt settings are missing.");
builder.Services.AddInfrastructure(connectionString, jwtOptions);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;   // keep "sub" and "role" as they are in the token
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            NameClaimType = "name",
            RoleClaimType = "role"          // makes [Authorize(Roles = "Student")] read the "role" claim
        };
    });
builder.Services.AddAuthorization();

// TODO (Noel): register SessionLifecycleWorker once ExecuteAsync is written:
// builder.Services.AddHostedService<SessionLifecycleWorker>();
// TODO (Noel): authentication (token) and the SessionOwnershipHandler

// Enums travel as names ("OutsideRadius"), not numbers, in both requests and responses.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddOpenApi();

// Unhandled exceptions become a 500 ProblemDetails response. Known failures
// (bad credentials, duplicate attempt) are caught in the controllers.
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();