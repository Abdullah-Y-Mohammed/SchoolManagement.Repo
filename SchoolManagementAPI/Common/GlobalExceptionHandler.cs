using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Common;

namespace SchoolManagementAPI.Common
{

    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            int status;
            string message;

            if (exception is AppException app)
            {
                status = app.StatusCode;
                message = app.Message;
            }
            else
            {
                logger.LogError(exception, "Unhandled exception");
                status = StatusCodes.Status500InternalServerError;
                message = "حدث خطأ غير متوقع.";
            }

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = message }, ct);
            return true;
        }
    }
}
