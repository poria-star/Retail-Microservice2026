using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Retail.Auth.Business.Exceptions;

namespace Retail.Auth.API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception,
                "An unhandled exception occurred. TraceId: {TraceId}",
                httpContext.TraceIdentifier);

            var (statusCode, title, detail) = exception switch
            {
                ArgumentException =>
                    (StatusCodes.Status400BadRequest,
                     "Bad Request",
                     exception.Message),

                ConflictException =>
                    (StatusCodes.Status409Conflict,
                     "Conflict",
                     exception.Message),

                KeyNotFoundException =>
                    (StatusCodes.Status404NotFound,
                     "Not Found",
                     exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal Server Error",
                     "An unexpected error occurred. Please try again later.")
            };

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }
    }
}