using FirebaseAdmin.Auth;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace PublicacionAuth.Middleware
{
    public class FirebaseAuthMiddleware
    {
        private readonly RequestDelegate _next;
        public FirebaseAuthMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var idToken = authHeader.Substring("Bearer ".Length).Trim();
                try
                {
                    var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);
                    var claims = new List<Claim> {
                    new Claim(ClaimTypes.NameIdentifier, decoded.Uid)
                };
                    var identity = new ClaimsIdentity(claims, "Firebase");
                    context.User = new ClaimsPrincipal(identity);
                }
                catch (Exception)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Invalid Firebase token");
                    return;
                }
            }
            await _next(context);
        }
    }
}
