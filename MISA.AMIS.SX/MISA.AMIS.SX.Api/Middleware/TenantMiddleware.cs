using Microsoft.AspNetCore.Http;
using MISA.AMIS.SX.Core.Common;
using System;
using System.Threading.Tasks;

namespace MISA.AMIS.SX.Api.Middleware
{
    /// <summary>
    /// Middleware for multi-tenancy
    /// Extracts tenant/user context from headers and stores in HttpContext.Items
    /// </summary>
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // ? Ki?m tra n?u ?ã có TenantId (tránh duplicate khi hot reload)
            if (!context.Items.ContainsKey("TenantId"))
            {
                // Extract X-Tenant-Id from header
                if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantIdValue))
                {
                    if (Guid.TryParse(tenantIdValue, out var tenantId))
                    {
                        context.Items["TenantId"] = tenantId;
                    }
                    else
                    {
                        // Invalid GUID format, use default
                        context.Items["TenantId"] = DefaultValues.Tenant.Id;
                    }
                }
                else
                {
                    // No header provided, use default tenant "MISA"
                    context.Items["TenantId"] = DefaultValues.Tenant.Id;
                }
            }

            // ? Ki?m tra n?u ?ã có UserId (tránh duplicate khi hot reload)
            if (!context.Items.ContainsKey("UserId"))
            {
                // Extract X-User-Id from header
                if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdValue))
                {
                    if (Guid.TryParse(userIdValue, out var userId))
                    {
                        context.Items["UserId"] = userId;
                    }
                    else
                    {
                        // Invalid GUID format, use default
                        context.Items["UserId"] = DefaultValues.User.Id;
                    }
                }
                else
                {
                    // No header provided, use default user "Ph?m Th?"
                    context.Items["UserId"] = DefaultValues.User.Id;
                }
            }

            await _next(context);
        }
    }
}
