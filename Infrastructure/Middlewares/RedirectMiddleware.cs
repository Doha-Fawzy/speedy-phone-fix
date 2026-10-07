using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SPEEDYPHONEFIX.v2.Infrastructure.Middlewares
{
    public class RedirectMiddleware
    {
        private readonly RequestDelegate _next;
        
        // Dictionary holding the legacy URL mappings (Old Path -> New Path).
        // Uses OrdinalIgnoreCase so it gracefully handles casing variations.
        private readonly Dictionary<string, string> _redirectRules = new(StringComparer.OrdinalIgnoreCase)
        {
            // Sample Legacy Routes mapped to our new Clean Architecture routing
            { "/old-category/iphone-12-screen-repair.html", "/Product/iphone-12-screen-repair" },
            { "/services/samsung-battery-replacement", "/Product/samsung-battery-replacement" },
            { "/portfolio/ipad-pro-glass-fix", "/Product/ipad-pro-glass-fix" }
        };

        public RedirectMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestPath = context.Request.Path.Value;

            // 1. Extract path and check if it matches a known legacy route
            if (!string.IsNullOrEmpty(requestPath) && _redirectRules.TryGetValue(requestPath, out var newPath))
            {
                // 2. Set 301 Permanent Redirect to protect SEO rankings
                context.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                
                // 3. Provide the new Location
                context.Response.Headers["Location"] = newPath;
                
                // 4. Short-circuit the pipeline immediately
                return;
            }

            // 5. If no match is found, continue normal execution
            await _next(context);
        }
    }
}
