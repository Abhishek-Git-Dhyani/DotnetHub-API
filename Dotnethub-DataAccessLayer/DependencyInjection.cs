using Microsoft.Extensions.DependencyInjection;

namespace Dotnethub_DataAccessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection service)
        {
            service.AddTransient<MongoDbContext>();            
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            return service;
        }
    }
}
