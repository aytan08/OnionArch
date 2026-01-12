using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OnionArch.Application.Profiles;
using OnionArch.Application.Services.Concretes;
using OnionArch.Application.Services.Interfaces;
using System.Security.Cryptography.X509Certificates;

namespace OnionArch.Application;

public static  class ServiceRegistration
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { cfg.AddProfile<MapperProfile>(); });
        services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
        services.AddScoped<ICategoryService, CategoryService>();
    }
}