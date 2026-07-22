using System.Text.Json;
using TheatricalPlayers.Api.Models;
using TheatricalPlayers.Domain.Exceptions;

namespace TheatricalPlayers.Api.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (PlayNotFoundException ex)
        {
            await HandleException(
                context,
                StatusCodes.Status404NotFound,
                ex.Message);
        }
        catch (ArgumentException ex)
        {
            await HandleException(
                context,
                StatusCodes.Status400BadRequest,
                ex.Message);
        }
        catch (Exception)
        {
            await HandleException(
                context,
                StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno.");
        }
    }

    private static async Task HandleException(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.StatusCode = statusCode;

        context.Response.ContentType = "application/json";

        var error = new ApiError
        {
            StatusCode = statusCode,
            Message = message,
            Timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(error));
    }
}