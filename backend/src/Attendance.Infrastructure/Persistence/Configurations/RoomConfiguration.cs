using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("room");
        builder.HasKey(r => r.RoomId);
        builder.Property(r => r.RoomId).HasColumnName("room_id");
        builder.Property(r => r.Name).HasColumnName("name");
        builder.HasIndex(r => r.Name).IsUnique();
        builder.Property(r => r.Latitude).HasColumnName("latitude");
        builder.Property(r => r.Longitude).HasColumnName("longitude");
        // The schema says integer, the class diagram says short: stored as integer, read back as short.
        builder.Property(r => r.RadiusMetres).HasColumnName("radius_m").HasConversion<int>();
    }
}
