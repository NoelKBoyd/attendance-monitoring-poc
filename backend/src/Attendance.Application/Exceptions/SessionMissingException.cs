namespace Attendance.Application.Exceptions;

// The session id in the address does not exist. The controller turns it into 404 Not Found.
public class SessionMissingException : Exception
{
    public SessionMissingException(long sessionId)
        : base($"Teaching session {sessionId} does not exist.")
    {
    }
}
