
using Microsoft.AspNetCore.Http;
using Sanad.DAL.Context;
using System.Threading.Tasks;
using System.Linq;
using global::Sanad.DAL.Context;

namespace Sanad.API.Middlewares
{
    public class BlacklistMiddleware
    {
        private readonly RequestDelegate _next;

        public BlacklistMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, SanadDbContext db)
        {
            var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (!string.IsNullOrEmpty(token))
            {
                var blacklisted = db.BlacklistedTokens.FirstOrDefault(t => t.Token == token);
                if (blacklisted != null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("هذا التوكن ملغى.");
                    return;
                }
            }

            await _next(context);
        }
    }
}


