using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Attendance.Api.ErrorHandling;

/// <summary>
/// Turns a unique-index clash (e.g. two quick taps registering the same attempt) into 409 Conflict
/// instead of 500. Any other exception is left for the default handler.
/// </summary>
public class UniqueViolationExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;

    public UniqueViolationExceptionHandler(IProblemDetailsService problemDetails)
    {
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } })
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = "This request clashed with one already saved. Please try again."
            }
        });
    }
}
