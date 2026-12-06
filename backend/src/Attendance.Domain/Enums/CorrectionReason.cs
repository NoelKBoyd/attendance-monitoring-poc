namespace Attendance.Domain.Enums;

// Values start at 1 to match the seeded lookup table ids.
public enum CorrectionReason
{
    RegistrationError = 1,
    TechnicalProblem,
    LateArrival,
    AuthorisedAbsence,
    IncorrectClassOrStudentSelection,
    Other
}
