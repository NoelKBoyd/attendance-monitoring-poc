using Attendance.Domain.Enums;

namespace Attendance.Domain.Entities;

public class RegistrationAttempt
{
    public long AttemptId { get; private set; }
    public long RecordId { get; private set; }
    public short AttemptNo { get; private set; }
    public VerificationOutcome Outcome { get; private set; }
    public short? DistanceMetres { get; private set; }
    public DateTime AttemptedAt { get; private set; }

    private RegistrationAttempt() { } // for Entity Framework Core

    // The sequence diagram shows «create» RegistrationAttempt(attemptNo, outcome, distanceMetres, now).
    // recordId is added here because the attempt must know which record it belongs to.
    public RegistrationAttempt(long recordId, short attemptNo, VerificationOutcome outcome, short? distanceMetres, DateTime attemptedAt)
    {
        if attemptNo != 1 && attemptNo != 2
        {
            throw new ArgumentOutOfRangeException(nameof(attemptNo), "Attempt number must be 1 or 2.");
        }
        RecordId = recordId;
        AttemptNo = attemptNo;
        Outcome = outcome;
        DistanceMetres = distanceMetres;
        AttemptedAt = attemptedAt;
    }
}
