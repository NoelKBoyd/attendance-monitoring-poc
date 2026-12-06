using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.UnitTests;

// Assumption under test: registration is open only while the session is InProgress,
// which is the half-open window [StartsAt, EndsAt). StartsAt counts as in, EndsAt counts as out.
public class TeachingSessionTests
{
    private static readonly DateTime Start = new(2026, 12, 7, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = Start.AddHours(1);

    private static TeachingSession NewSession() => new(occurrenceId: 1, roomId: 1, SessionType.Lecture, Start, End);

    // ---------- Constructor ----------

    [Theory]
    [InlineData(0)]    // ends at the same moment it starts
    [InlineData(-60)]  // ends before it starts
    public void Constructor_EndNotAfterStart_Throws(int endOffsetMinutes)
    {
        Assert.Throws<ArgumentException>(() =>
            new TeachingSession(1, 1, SessionType.Lecture, Start, Start.AddMinutes(endOffsetMinutes)));
    }

    // ---------- StateAt and IsOpenForRegistration: the exact boundaries ----------
    // InlineData cannot hold a DateTime, so each case is an anchor ("start" or "end") plus an offset in ticks.

    [Theory]
    [InlineData("start", -1, SessionState.Upcoming, false)]           // one tick before StartsAt
    [InlineData("start", 0, SessionState.InProgress, true)]           // exactly StartsAt: opens
    [InlineData("end", -1, SessionState.InProgress, true)]            // one tick before EndsAt: still open
    [InlineData("end", 0, SessionState.FinalisationPending, false)]   // exactly EndsAt: closes
    [InlineData("end", 1, SessionState.FinalisationPending, false)]   // after EndsAt, not yet finalised
    public void StateAt_AndRegistration_AtBoundaries(string anchor, long offsetTicks, SessionState expectedState, bool expectedOpen)
    {
        // Arrange
        var session = NewSession();
        var now = (anchor == "start" ? Start : End).AddTicks(offsetTicks);

        // Act / Assert
        Assert.Equal(expectedState, session.StateAt(now));
        Assert.Equal(expectedOpen, session.IsOpenForRegistration(now));
    }

    // ---------- MarkFinalised ----------

    [Fact]
    public void MarkFinalised_AtEndsAt_SetsFinalisedAndClosesRegistration()
    {
        // Arrange
        var session = NewSession();

        // Act
        session.MarkFinalised(End);                 // exactly EndsAt is allowed

        // Assert
        Assert.Equal(End, session.FinalisedAt);
        Assert.Equal(SessionState.Finalised, session.StateAt(End.AddHours(1)));
        Assert.False(session.IsOpenForRegistration(End.AddHours(1)));
    }

    [Fact]
    public void StateAt_WhenFinalised_IsFinalisedWhateverTheTime()
    {
        // Arrange
        var session = NewSession();
        session.MarkFinalised(End);

        // Act / Assert: the FinalisedAt check comes before the time checks
        Assert.Equal(SessionState.Finalised, session.StateAt(Start.AddMinutes(-10)));
        Assert.Equal(SessionState.Finalised, session.StateAt(Start.AddMinutes(30)));
    }

    [Fact]
    public void MarkFinalised_BeforeEndsAt_ThrowsAndStaysUnfinalised()
    {
        // Arrange
        var session = NewSession();

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => session.MarkFinalised(End.AddTicks(-1)));
        Assert.Null(session.FinalisedAt);
    }

    [Fact]
    public void MarkFinalised_Twice_ThrowsAndKeepsFirstTime()
    {
        // Arrange
        var session = NewSession();
        session.MarkFinalised(End);

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => session.MarkFinalised(End.AddMinutes(5)));
        Assert.Equal(End, session.FinalisedAt);
    }
}
