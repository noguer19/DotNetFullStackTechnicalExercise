namespace HardwareStore.Application.Interfaces;

public interface IProductRequest
{
    string? Name { get; }
    string? Code { get; }
    string? Description { get; }
    decimal? Price { get; }
}

