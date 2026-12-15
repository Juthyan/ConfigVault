using ConfigVault.Application.Exceptions;
using ConfigVault.Domain;

namespace ConfigVault.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate _next, ILogger<ExceptionHandlingMiddleware> _logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

        }
        catch (NotFoundException e)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }
            _logger.LogWarning(e.Message);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = "Configuration version not found." });

        }
        catch (DomainException e)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }
            _logger.LogWarning(e.Message);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." });

        }
        catch (Exception e)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            _logger.LogError(e, "An unexpected error occurred. Please try again later.");
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred. Please try again later." });
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(
    this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}