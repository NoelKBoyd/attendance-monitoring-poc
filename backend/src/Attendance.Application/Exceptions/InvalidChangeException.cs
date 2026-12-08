namespace Attendance.Application.Exceptions;

// «InvalidChange» on the Tutor Override sequence diagram (BR18, BR21). The controller turns it into 400 Bad Request.
// The domain throws ArgumentException or InvalidOperationException; the service wraps them in this,
// so the controller only needs to know Application exceptions.
public class InvalidChangeException : Exception
{
    public InvalidChangeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
