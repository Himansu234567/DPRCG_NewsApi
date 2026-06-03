using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

using DprCG.Repository.Factory;
//using DprCG.Repository.
using DprCG.Repository.Repositories.Interfaces;
using DprCG.Repository.Repositories.Repository;

namespace DprCG.Repository.Container
{
    public static class CustomContainer
    {
        public static void AddCustomContainer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 🔌 CONNECTION FACTORY (EXACT SAME STYLE AS ECLIP)
            IDprCGDBConnectionFactory factory =
                new DprCGDBConnectionFactory(
                    configuration.GetConnectionString("DBconnectionDprCG"));

            services.AddSingleton<IDprCGDBConnectionFactory>(factory);

            // 📦 REPOSITORIES

            services.AddScoped<INewsRepository, NewsRepository>();
            

            // Add more repositories here exactly like EclipApi
        }
    }
}
