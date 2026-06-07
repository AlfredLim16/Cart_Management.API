using Cart_Management.Core.Exceptions;
using System.Text.Json;

namespace Cart_Management.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        // Constructor to inject the next middleware and logger
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // method to handle exceptions during the request processing
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (UserException ex)
            {
                _logger.LogWarning(ex, "User error");
                await WriteResponse(context, StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning(ex, "Business error");
                await WriteResponse(context, StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (DataException ex)
            {
                _logger.LogError(ex, "Data error");
                await WriteResponse(context, StatusCodes.Status500InternalServerError, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                await WriteResponse(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        // method to write the error response in JSON format
        private static async Task WriteResponse(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            var result = JsonSerializer.Serialize(new { error = message });
            await context.Response.WriteAsync(result);
        }
    }
}
