using HardwareStore.Domain.Models;

namespace HardwareStore.Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}

