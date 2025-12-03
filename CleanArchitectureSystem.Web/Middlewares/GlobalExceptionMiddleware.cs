using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace CleanArchitectureSystem.Web.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(
                    ex,
                    "Excepción no controlada en la petición {Method} {Path}",
                    context.Request?.Method,
                    context.Request?.Path.Value
                );

                if (context.Response.HasStarted)
                {
                    _logger.LogWarning(
                        "No se puede escribir la respuesta de error porque la respuesta ya comenzó a enviarse al cliente."
                    );

                    throw;
                }

                await EscribirRespuestaErrorAsync(context, ex);
            }
        }

        private async Task EscribirRespuestaErrorAsync(HttpContext context, Exception ex)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json; charset=utf-8";

            var problem = new ProblemDetails
            {
                Status = context.Response.StatusCode,
                Title = "Error interno del servidor",
                Detail = "Ocurrió un error inesperado. Intente nuevamente. " +
                          "Si el problema persiste, contacte al administrador del sistema.",
                Instance = context.Request?.Path.Value
            };

            var opcionesJson = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };

            var json = JsonSerializer.Serialize(problem, opcionesJson);
            await context.Response.WriteAsync(json);
        }
    }
}
