namespace Attendance.Domain.Entities;

public class Room
{
    public long RoomId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Latitude { get; private set; }
    public decimal Longitude { get; private set; }
    public short RadiusMetres { get; private set; }

    private Room() { } // for Entity Framework Core

    public Room(string name, decimal latitude, decimal longitude, short radiusMetres)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Room name is required.", nameof(name));
        }
        if (radiusMetres <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radiusMetres), "Radius must be greater than zero.");
        }
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        RadiusMetres = radiusMetres;
    }
}
