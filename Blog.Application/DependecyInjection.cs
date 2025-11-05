using Blog.Application.Mapping;
using Blog.Application.Services.Auth;
using Microsoft.Extensions.DependencyInjection;


namespace Blog.Application
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddProfile<AppMapper>());
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}
