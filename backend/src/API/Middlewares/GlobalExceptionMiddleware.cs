using System.Net;
using System.Text.Json;
using VetBook.SharedKernel.Common;
using VetBook.SharedKernel.Exceptions;

namespace VetBook.API.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex, "Erro nao tratado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            DomainException domainEx => (HttpStatusCode.BadRequest,
                ApiResponse.Fail(domainEx.Message)),

            NotFoundException notFoundEx => (HttpStatusCode.NotFound,
                ApiResponse.Fail(notFoundEx.Message)),

            UnauthorizedAccessException => (HttpStatusCode.Unauthorized,
                ApiResponse.Fail("Acesso nao autorizado.")),

            _ => (HttpStatusCode.InternalServerError,
                ApiResponse.Fail("Ocorreu um erro interno. Por favor, tente novamente."))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
