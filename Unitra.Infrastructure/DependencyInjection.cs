using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Unitra.Application.Abstractions.Identity;
using Unitra.Application.Abstractions.Persistence;
using Unitra.Infrastructure.Identity;
using Unitra.Infrastructure.Identity.Options;
using Unitra.Infrastructure.Persistence;

namespace Unitra.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Issuer),
                "Jwt issuer is required.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Audience),
                "Jwt audience is required.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.SecretKey),
                "Jwt secret key is required.")
            .Validate(
                options => options.SecretKey.Length >= 32,
                "Jwt secret key must be at least 32 characters.")
            .Validate(
                options => options.AccessTokenExpirationMinutes > 0,
                "Access token expiration must be positive.")
            .Validate(
                options => options.RefreshTokenExpirationDays > 0,
                "Refresh token expiration must be positive.")
            .ValidateOnStart();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<UnitraDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddDbContext<UnitraDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<UnitraDbContext>());

        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddEntityFrameworkStores<UnitraDbContext>()
            .AddDefaultTokenProviders();

        services.AddHttpContextAccessor();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}