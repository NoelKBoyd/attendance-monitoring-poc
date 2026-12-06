using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Persistence;

// «unitofwork» on the class diagram: one SaveChangesAsync commits the attempt, status and history together (ADR-009).
public class AttendanceDbContext : DbContext
{
    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<ModuleOccurrence> ModuleOccurrences => Set<ModuleOccurrence>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<TeachingSession> TeachingSessions => Set<TeachingSession>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<RegistrationAttempt> RegistrationAttempts => Set<RegistrationAttempt>();
    public DbSet<AttendanceHistoryEntry> AttendanceHistory => Set<AttendanceHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TODO: map table and column names to the schema (snake_case), keys, the many-to-many
        // links (tutors, enrolled on) and the seeded lookup tables. Next skeleton step.
        base.OnModelCreating(modelBuilder);
    }
}
