using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

public sealed record RegistrationResult(bool Succeeded, VerificationOutcome? Outcome, RefusalReason? Reason, int AttemptsLeft)
{
    public static RegistrationResult Refused(RefusalReason reason) => new(false, null, reason, 0);
    public static RegistrationResult Checked(VerificationOutcome outcome, int attemptsLeft) => new(outcome == VerificationOutcome.InsideRadius, outcome, null, attemptsLeft);
}