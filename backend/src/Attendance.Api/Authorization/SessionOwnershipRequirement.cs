using Microsoft.AspNetCore.Authorization;

namespace Attendance.Api.Authorization;

public class SessionOwnershipRequirement : IAuthorizationRequirement
{
}
