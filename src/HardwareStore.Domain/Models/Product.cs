namespace HardwareStore.Domain.Models;

public class Product
{
    public string Id { get; set; } = "";
    public required string Name { get; set; }
    public required string Code { get; set; }
    public string? Description { get; set; }
    public required decimal Price { get; set; }

    public static Product Create(string name, string code, string? description, decimal price)
    {
        return new Product
        {
            Id = Guid.NewGuid().ToString(),
            Name = name,
            Code = code,
            Description = description,
            Price = price
        };
    }

    public void Update(string name, string code, string description, decimal price)
    {
        Name = name.Trim();
        Code = code;
        Description = description.Trim();
        Price = price;
    }
}

