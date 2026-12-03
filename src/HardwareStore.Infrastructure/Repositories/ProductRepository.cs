using HardwareStore.Application.Interfaces;
using HardwareStore.Domain.Models;

namespace HardwareStore.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}

