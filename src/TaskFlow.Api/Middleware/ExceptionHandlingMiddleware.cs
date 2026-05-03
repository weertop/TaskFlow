using System.Net;
using System.Text.Json;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Api.Middleware;

/// <summary>
/// Middleware global de manejo de excepciones.
/// 
/// PROPOSITO: Capturar TODAS las excepciones no controladas y devolver
/// respuestas HTTP consistentes en formato JSON.
/// 
/// VENTAJAS:
/// 1. Consistencia: todos los errores tienen el mismo formato
/// 2. Seguridad: no se filtran detalles internos en 500
/// 3. Centralizado: evita try-catch en cada controlador
/// 4. Logging: registra el error completo para debugging
/// 
/// FLUJO:
/// 1. Excepcion ocurre en cualquier capa
/// 2. Viaja hacia arriba sin ser atrapada
/// 3. Este middleware la captura antes de que ASP.NET devuelva un error generico
/// 4. Mapea la excepcion a un HTTP status code y respuesta JSON
/// </summary>
public class ExceptionHandlingMiddleware
{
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
            _logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            // Errores de dominio: usan el codigo definido en la excepcion
            DomainException domainEx => (domainEx.StatusCode, domainEx.Message),

            // Errores de validacion de FluentValidation (se capturan del ValidationException de FluentValidation)
            FluentValidation.ValidationException validationEx => (
                400,
                string.Join("; ", validationEx.Errors.Select(e => e.ErrorMessage))
            ),

            // Error generico: 500 sin detalles internos (seguridad)
            _ => (500, "Ha ocurrido un error interno en el servidor.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new { error = message, statusCode };
        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}
