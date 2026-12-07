using Attendance.Application.Verification;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.UnitTests;

// Positions are placed due north of the room centre, so only latitude changes and the
// expected distance is known exactly. "Within the radius" includes the edge itself.
public class GeofenceStrategyTests
{
    private const double EarthRadiusMetres = 6_371_000;
    private const decimal CentreLatitude = 53.3790m;
    private const decimal CentreLongitude = -1.4660m;
    private const short Radius = 50;

    private static Room NewRoom() => new("Test Room", CentreLatitude, CentreLongitude, Radius);

    // A point the given number of metres due north of the room centre.
    private static Coordinates NorthBy(double metres)
    {
        var degrees = metres / EarthRadiusMetres * 180.0 / Math.PI;
        return new Coordinates(CentreLatitude + (decimal)degrees, CentreLongitude);
    }

    [Fact]
    public void Check_AtCentre_IsInsideWithZeroDistance()
    {
        // Arrange
        var strategy = new GeofenceStrategy();

        // Act
        var result = strategy.Check(new Coordinates(CentreLatitude, CentreLongitude), NewRoom());

        // Assert
        Assert.Equal(VerificationOutcome.InsideRadius, result.Outcome);
        Assert.Equal((short)0, result.DistanceMetres);
    }

    [Fact]
    public void Check_FarOutside_IsOutsideWithDistance()
    {
        // Arrange
        var strategy = new GeofenceStrategy();

        // Act
        var result = strategy.Check(NorthBy(100), NewRoom());

        // Assert
        Assert.Equal(VerificationOutcome.OutsideRadius, result.Outcome);
        Assert.Equal((short)100, result.DistanceMetres);
    }

    [Theory]
    [InlineData(50, VerificationOutcome.InsideRadius)]   // exactly on the edge: counts as inside
    [InlineData(51, VerificationOutcome.OutsideRadius)]  // one metre past the edge
    public void Check_AtTheEdge(double metres, VerificationOutcome expected)
    {
        // Arrange
        var strategy = new GeofenceStrategy();

        // Act
        var result = strategy.Check(NorthBy(metres), NewRoom());

        // Assert
        Assert.Equal(expected, result.Outcome);
        Assert.Equal((short)metres, result.DistanceMetres);
    }

    [Fact]
    public void Check_VeryFarAway_CapsDistanceInsteadOfOverflowing()
    {
        // Arrange: about 111 km north, more than a short can hold in metres
        var strategy = new GeofenceStrategy();
        var farAway = new Coordinates(CentreLatitude + 1m, CentreLongitude);

        // Act
        var result = strategy.Check(farAway, NewRoom());

        // Assert
        Assert.Equal(VerificationOutcome.OutsideRadius, result.Outcome);
        Assert.Equal(short.MaxValue, result.DistanceMetres);
    }
}
