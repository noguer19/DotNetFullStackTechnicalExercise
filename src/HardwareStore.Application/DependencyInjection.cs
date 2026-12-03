using FluentValidation;
using HardwareStore.Application.Interfaces;
using HardwareStore.Application.Services;
using HardwareStore.Application.Validations;
using Microsoft.Extensions.DependencyInjection;

namespace HardwareStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>(ServiceLifetime.Singleton);
        return services;
    }
}

    