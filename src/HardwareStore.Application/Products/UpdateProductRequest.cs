using HardwareStore.Application.Interfaces;

namespace HardwareStore.Application.Products;

public record UpdateProductRequest(string? Name, string? Code, string? Description, decimal? Price) : IProductRequest;
