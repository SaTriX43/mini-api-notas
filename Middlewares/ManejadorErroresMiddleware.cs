using System.Net;
using Serilog;

namespace TuProyecto.Middleware
{
    public class ManejadorErroresMiddleware
    {
        private readonly RequestDelegate _next;

        public ManejadorErroresMiddleware(RequestDelegate next)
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
                await ManejarErrorAsync(context, ex);
            }
        }

        private static Task ManejarErrorAsync(HttpContext context, Exception ex)
        {
            Log.Error(ex, "Error no manejado en la aplicación");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var errorResponse = new
            {
                status = 500,
                mensaje = "Ha ocurrido un error inesperado. Intente más tarde."
            };

            return context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}
