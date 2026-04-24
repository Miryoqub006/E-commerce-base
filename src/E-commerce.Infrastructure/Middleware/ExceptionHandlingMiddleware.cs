using E_commerce.Application.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient; // Add this using directive
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System.Text.Json;

namespace E_commerce.Infrastructure.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;

    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            var logger = context.RequestServices.GetRequiredService<IAppLogger<ExceptionHandlingMiddleware>>();
            context.Response.ContentType = "application/json";
            if (ex.InnerException is SqlException sqlExeption)
            {
                
                logger.LogError(sqlExeption,"A database error occurred.");

                switch (sqlExeption.Number)
                {
                    case 2627: // Unique constraint error
                        context.Response.StatusCode = StatusCodes.Status409Conflict;
                        await context.Response.WriteAsync("Unique constraint error");
                        break;
                    case 547: // Foreign key violation
                        context.Response.StatusCode = StatusCodes.Status409Conflict;
                        await context.Response.WriteAsync("Foreign key violation");
                        break;
                    case 515: // Cannot insert the value NULL into column
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsync("Cannot insert the value NULL into column");
                        break;
                    default:
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        await context.Response.WriteAsync("A database error occurred.");
                        break;
                }
            }
            else
            {
                logger.LogError(ex, "Efcore exception occurred.");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An error occurred while updating the database.");
            }
        }
        catch (Exception ex)
        {
            var logger = context.RequestServices.GetRequiredService<IAppLogger<ExceptionHandlingMiddleware>>();
            logger.LogError(ex, "An unexpected error occurred.");

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            var errorResponse = new
            {
                Message = "An unexpected error occurred.",
                Error = ex.Message
            };
            // Manually serialize and write JSON to the response stream
            var json = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(json, Encoding.UTF8);
        }
    }
}
