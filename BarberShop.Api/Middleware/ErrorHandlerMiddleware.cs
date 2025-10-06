using BarberShop.Application.Common;
using Serilog;

namespace BarberShop.Api.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception");

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                var response = Result<string>.Fail("Error interno del servidor", ex.Message);
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}

