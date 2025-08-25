using Microsoft.AspNetCore.DataProtection;

namespace Bootcamp.API.Middlewares
{
    public class AccessTokenMiddleware(RequestDelegate next, IDataProtectionProvider dataProtectionProvider)
    {
        private readonly RequestDelegate _next = next;
        private readonly IDataProtector _dataProtector = dataProtectionProvider.CreateProtector("AccessTokenProtector");

        public async Task InvokeAsync(HttpContext context)
        {
            // Only process requests that start with "api/"
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                var protectedToken = context.Request.Headers.Authorization;

                if (!string.IsNullOrEmpty(protectedToken))
                {
                    var accessToken = _dataProtector.Unprotect(protectedToken);

                    if (!string.IsNullOrEmpty(accessToken))
                    {
                        context.Request.Headers.Authorization = $"Bearer {accessToken}";
                    }
                }
            }

            await _next(context);
        }
    }
}
