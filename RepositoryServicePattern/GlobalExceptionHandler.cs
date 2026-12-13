using Microsoft.AspNetCore.Diagnostics;
using RepositoryServicePattern.Common.Exceptions;
using RepositoryServicePattern.Common.Models;

namespace RepositoryServicePattern
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, message, errors) = exception switch
            {
                ValidationException ex => (StatusCodes.Status400BadRequest, ex.Message, ex.Errors),

                NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message, (object?)null),

                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occured", (object?)null)
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "An unexpected error occurred while processing the request.");
            }

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var response = ApiResponse<object>.ErrorResponse(message, errors, statusCode);

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
