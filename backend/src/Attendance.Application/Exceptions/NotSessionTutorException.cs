namespace Attendance.Application.Exceptions;

// «NotSessionTutor» on the Tutor Override sequence diagram (BR08). The controller turns it into 403 Forbidden.
public class NotSessionTutorException : Exception
{
    public NotSessionTutorException(long userId, long sessionId)
        : base($"User {userId} does not tutor session {sessionId}.")
    {
    }
}
