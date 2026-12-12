using System.Net;
using System.Text.Json;

namespace PayrollCalculator.API.Middleware;

public class ExceptionHandlingMiddleWare
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleWare(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "An unexpected error occured.",
                error = ex.Message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response)
            );
        }
    }
}