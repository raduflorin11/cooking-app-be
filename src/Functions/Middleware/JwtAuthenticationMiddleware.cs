using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Functions.Middleware;

/// <summary>
/// Middleware that validates JWT tokens and populates HttpContext.User for authenticated requests.
/// </summary>
public class JwtAuthenticationMiddleware(IConfiguration configuration, ILogger<JwtAuthenticationMiddleware> logger) : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var httpContext = context.GetHttpContext();

        if (httpContext is not null)
        {
            // Ensure IHttpContextAccessor has the current HttpContext
            var httpContextAccessor = context.InstanceServices.GetService<IHttpContextAccessor>();
            if (httpContextAccessor is not null)
            {
                httpContextAccessor.HttpContext = httpContext;
            }

            var authHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader["Bearer ".Length..].Trim();

                // Remove any surrounding quotes that might have been copied from JSON response
                token = token.Trim('"');

                var principal = ValidateToken(token);

                if (principal is not null)
                {
                    httpContext.User = principal;
                    logger.LogInformation("[JWT] User authenticated: {UserId}", 
                        principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                        ?? principal.FindFirst("sub")?.Value);
                }
                else
                {
                    logger.LogWarning("[JWT] Token validation failed");
                }
            }
        }

        await next(context);
    }

    private System.Security.Claims.ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var jwtSecret = configuration["Jwt:Secret"];
            var jwtIssuer = configuration["Jwt:Issuer"];
            var jwtAudience = configuration["Jwt:Audience"];

            logger.LogDebug("[JWT] Validating with Issuer: {Issuer}, Audience: {Audience}", jwtIssuer, jwtAudience);

            if (string.IsNullOrEmpty(jwtSecret))
            {
                logger.LogError("[JWT] JWT Secret is not configured!");
                return null;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtSecret);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[JWT] Token validation exception");
            return null;
        }
    }
}
