namespace Attendance.Application.Exceptions;

// «RecordMissing» on the Tutor Override sequence diagram. The controller turns it into 404 Not Found.
public class RecordMissingException : Exception
{
    public RecordMissingException(long recordId)
        : base($"Attendance record {recordId} does not exist.")
    {
    }
}
