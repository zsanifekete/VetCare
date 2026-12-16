
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using VetCare.API.Services;
using VetCare.Application.Interfaces;
using VetCare.Infrastructure.Identity;

namespace VetCare.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key is not configured.");

        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger(nameof(AuthenticationExtensions));
                        logger.LogWarning(
                            "JWT validation failed: {FailureType}.",
                            context.Exception.GetType().Name);

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var userId = context.Principal?
                            .FindFirstValue(ClaimTypes.NameIdentifier);
                        if (string.IsNullOrEmpty(userId))
                        {
                            context.Fail("The token does not identify a user.");
                            return;
                        }

                        var userManager = context.HttpContext.RequestServices
                            .GetRequiredService<UserManager<ApplicationUser>>();
                        var user = await userManager.FindByIdAsync(userId);
                        if (user is null || !user.IsActive)
                        {
                            context.Fail("The user account is unavailable.");
                            return;
                        }

                        var tokenSecurityStamp = context.Principal?
                            .FindFirst("security_stamp")?.Value;
                        if (!string.Equals(
                            tokenSecurityStamp,
                            user.SecurityStamp,
                            StringComparison.Ordinal))
                        {
                            context.Fail("The user's security stamp has changed.");
                            return;
                        }

                        var tokenRoles = context.Principal!
                            .FindAll(ClaimTypes.Role)
                            .Select(claim => claim.Value)
                            .OrderBy(role => role, StringComparer.Ordinal);
                        var currentRoles = (await userManager.GetRolesAsync(user))
                            .OrderBy(role => role, StringComparer.Ordinal);

                        if (!tokenRoles.SequenceEqual(currentRoles))
                        {
                            context.Fail("The user's roles have changed.");
                        }
                    }
                };
            });

        return services;
    }
}
