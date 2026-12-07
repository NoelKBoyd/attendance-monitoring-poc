using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Persistence;
using Attendance.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Attendance.Infrastructure;

// Called once from Program.cs (the composition root). This is the ONLY place the Api touches Infrastructure.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, JwtOptions JwtOptions)
    {
        services.AddDbContext<AttendanceDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton(JwtOptions);
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
        return services;
    }
}
