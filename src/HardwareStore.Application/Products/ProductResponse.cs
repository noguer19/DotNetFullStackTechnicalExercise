using HardwareStore.Domain.Models;

namespace HardwareStore.Application.Products;

public record ProductResponse(string Id, string Name, string Code, string Description, decimal Price)
{
    public static ProductResponse FromDomain(Product product) => new(
        product.Id,
        product.Name,
        product.Code,
        product.Description!,
        product.Price);
}