using Attendance.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Attendance.Api.Authorization;

public class SessionOwnershipHandler : AuthorizationHandler<SessionOwnershipRequirement, TeachingSession>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        SessionOwnershipRequirement requirement, TeachingSession resource)
    {
        // TODO (Noel): succeed only if the signed-in user tutors this session
        throw new NotImplementedException();
    }
}
