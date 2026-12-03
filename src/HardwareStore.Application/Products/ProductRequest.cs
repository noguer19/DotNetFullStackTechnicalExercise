using HardwareStore.Application.Interfaces;

namespace HardwareStore.Application.Products;

public record CreateProductRequest(string? Name, string? Code, string? Description, decimal? Price) : IProductRequest;

