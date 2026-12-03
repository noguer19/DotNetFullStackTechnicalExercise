using HardwareStore.Application.Interfaces;
using HardwareStore.Domain.Models;

namespace HardwareStore.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<Product?>(new Product { Id = id, Name = "Sample Product", Code = "SAMPLE-CODE", Price = 100.00m });
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}

