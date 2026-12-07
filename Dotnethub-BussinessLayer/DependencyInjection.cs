using Dotnethub_BussinessLayer.HostedService;
using Dotnethub_BussinessLayer.Services;
using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace Dotnethub_BussinessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBussinessLayer(this IServiceCollection services)
        {
            services.AddScoped<IBlogService, BlogService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAzureBlobService, AzureBlobService>();
            services.AddTransient<INotification<MailAddress>, EmailService<MailAddress>>();
            services.AddTransient<IImageService, ImageService>();

            services.AddHostedService<DataSeederService>();

            services.AddAutoMapper(typeof(Program));

            return services;
        }
    }
}