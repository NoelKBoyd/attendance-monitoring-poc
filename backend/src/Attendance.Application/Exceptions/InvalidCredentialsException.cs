namespace Attendance.Application.Exceptions;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("University id or password is incorrect.")
    {
        
    }
}
