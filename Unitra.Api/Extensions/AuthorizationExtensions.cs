using Unitra.Application.Common.Security;

namespace Unitra.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddUnitraAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole(UnitraRoles.Admin));

            options.AddPolicy("ManagementOnly", policy =>
                policy.RequireRole(
                    UnitraRoles.Admin,
                    UnitraRoles.PropertyManager));

            options.AddPolicy("FinanceOnly", policy =>
                policy.RequireRole(
                    UnitraRoles.Admin,
                    UnitraRoles.PropertyManager,
                    UnitraRoles.Accountant));

            options.AddPolicy("MaintenanceOnly", policy =>
                policy.RequireRole(
                    UnitraRoles.Admin,
                    UnitraRoles.PropertyManager,
                    UnitraRoles.MaintenanceStaff));

            options.AddPolicy("ResidentOnly", policy =>
                policy.RequireRole(UnitraRoles.Resident));
        });

        return services;
    }
}