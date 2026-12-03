using HardwareStore.Application.Products;

namespace HardwareStore.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<ProductResponse> UpdateAsync(string id, UpdateProductRequest request, CancellationToken cancellationToken = default);
}

