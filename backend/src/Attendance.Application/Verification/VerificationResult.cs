using Attendance.Domain.Enums;

namespace Attendance.Application.Verification;

public sealed record VerificationResult(VerificationOutcome Outcome, short? DistanceMetres);
