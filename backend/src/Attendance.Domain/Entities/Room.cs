namespace Attendance.Domain.Entities;

public class Room
{
    public long RoomId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Latitude { get; private set; }
    public decimal Longitude { get; private set; }
    public short RadiusMetres { get; private set; }

    private Room() { } // for Entity Framework Core
}
