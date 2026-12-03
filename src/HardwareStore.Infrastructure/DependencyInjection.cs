using HardwareStore.Application.Interfaces;
using HardwareStore.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HardwareStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }
}

