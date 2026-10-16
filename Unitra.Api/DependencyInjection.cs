using System.Reflection;
using Unitra.API.Extensions;
using Unitra.Application;
using Unitra.Infrastructure;
using MediatR;

namespace Unitra.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
        {

               

            services.AddApplication();
            services.AddInfrastructure(configuration);
            services.AddJwtAuthentication(configuration);
            services.AddUnitraAuthorization();

            services.AddControllers();

            return services;
        }
    }
}
