using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.Services;
namespace NhaMinh.API.Middleware;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger) { _next = next; _logger = logger; }
    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (AppException ex) { await WriteAsync(context, ex.StatusCode, "Yêu cầu không hợp lệ", ex.Message); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled API exception");
            await WriteAsync(context, StatusCodes.Status500InternalServerError, "Lỗi máy chủ", "Đã xảy ra lỗi không mong muốn.");
        }
    }
    private static async Task WriteAsync(HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title, Detail = detail, Instance = context.Request.Path }, context.RequestAborted);
    }
}
