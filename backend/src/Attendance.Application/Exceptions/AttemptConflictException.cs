namespace Attendance.Application.Exceptions;

public class AttemptConflictException : Exception
{
    public AttemptConflictException(Exception innerException)
        : base("This registration attempt clashed with one already saved.", innerException)
    {
    }
}
