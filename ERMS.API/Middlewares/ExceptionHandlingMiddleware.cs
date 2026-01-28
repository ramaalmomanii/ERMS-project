using System.Net;
using System.Text.Json;
using ERMS.API.Models;
using ERMS.Core.Exceptions;

namespace ERMS.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        //It handles all exceptions , It converts them into a unified response ,HTTP Status Code

        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex,ex.Message);
                await HandleExceptionAsync(context, ex);

            
            }
        }

       private static Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    var response = new ApiErrorResponse();
    HttpStatusCode status;

    switch (exception)
    {
        case NotFoundException notFound:
            status = HttpStatusCode.NotFound;
            response.Error = new ApiError
            {
                Code = notFound.ErrorCode,
                Message = notFound.Message
            };
            break;

        case ForbiddenException forbidden:
            status = HttpStatusCode.Forbidden;
            response.Error = new ApiError
            {
                Code = forbidden.ErrorCode,
                Message = forbidden.Message
            };
            break;

        case BusinessException business:
            status = HttpStatusCode.Conflict;
            response.Error = new ApiError
            {
                Code = business.ErrorCode,
                Message = business.Message
            };
            break;

        default:
            status = HttpStatusCode.InternalServerError;
            response.Error = new ApiError
            {
                Code = "INTERNAL_SERVER_ERROR",
                Message = exception.Message
            };
            break;
    }

    context.Response.StatusCode = (int)status;
    context.Response.ContentType = "application/json";

    var json = JsonSerializer.Serialize(response);
    return context.Response.WriteAsync(json);
}



        }

    }

