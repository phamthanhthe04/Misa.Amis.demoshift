using System.Net;
using Microsoft.AspNetCore.Http;
using MISA.AMIS.SX.Core.Exceptions;
using System.Text.Json;

namespace MISA.AMIS.SX.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            var message = "An unexpected error occurred";

            if (exception is ArgumentException)
            {
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
            }
            else if (exception is KeyNotFoundException || exception is NotFoundException)
            {
                code = HttpStatusCode.NotFound;
                message = exception.Message;
            }
            // ? Handle MySQL duplicate key exception
            else if (exception is MySqlConnector.MySqlException mySqlEx)
            {
                if (mySqlEx.ErrorCode == MySqlConnector.MySqlErrorCode.DuplicateKeyEntry)
                {
                    code = HttpStatusCode.Conflict; // 409
                    message = "Mã ca làm vi?c ?ã t?n t?i"; // User-friendly message
                }
                else
                {
                    code = HttpStatusCode.InternalServerError;
                    message = "Database error occurred";
                }
            }

            // ? Ensure response hasn't started
            if (context.Response.HasStarted)
            {
                _logger.LogWarning("Response has already started, cannot write error response");
                return Task.CompletedTask;
            }

            // ? Clear any existing response
            context.Response.Clear();
            
            // ? Set response details
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            // ? Enhanced error response structure
            var result = JsonSerializer.Serialize(new 
            { 
                success = false, 
                message = message,
                statusCode = (int)code,
                error = exception.GetType().Name,
                timestamp = DateTime.UtcNow
            }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // ? Log detailed error
            _logger.LogWarning("Error Response: StatusCode={StatusCode}, Message={Message}", (int)code, message);

            return context.Response.WriteAsync(result);
        }
    }
}
