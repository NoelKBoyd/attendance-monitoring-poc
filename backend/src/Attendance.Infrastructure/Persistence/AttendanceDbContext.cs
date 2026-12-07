using Attendance.Domain.Entities;
using Attendance.Infrastructure.Persistence.Configurations;
using Attendance.Infrastructure.Persistence.Rows;
using Attendance.Infrastructure.Persistence.Seed;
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
    public DbSet<Enrolment> Enrolments => Set<Enrolment>();
    public DbSet<SessionTutor> SessionTutors => Set<SessionTutor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Lookup tables first, because the other tables point at them.
        LookupTables.Configure(modelBuilder);

        // Picks up every IEntityTypeConfiguration class in the Configurations folder.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AttendanceDbContext).Assembly);

        // Demo users, module, room, sessions and records for running the proof of concept
        DemoSeedData.Apply(modelBuilder);

        // No cascading deletes anywhere. Deleting a record must never silently delete its history (NFR08).
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
