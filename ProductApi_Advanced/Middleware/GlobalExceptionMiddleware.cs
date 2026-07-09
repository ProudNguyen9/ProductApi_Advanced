using ProductApi_Advanced.Models;
using System.Text.Json;

namespace ProductApi_Advanced.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Chuyển request đến middleware hoặc controller tiếp theo
            await _next(context);
        }
        catch (Exception ex)
        {
            // Nếu có lỗi thì xử lý tại đây
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var response = new ApiResponse<object>
        {
            Success = false,
            Message = "Đã xảy ra lỗi hệ thống.",
            Data = null
        };

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}