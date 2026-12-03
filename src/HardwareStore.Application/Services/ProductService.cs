using FluentValidation;
using HardwareStore.Application.Interfaces;
using HardwareStore.Application.Products;
using HardwareStore.Domain.Models;

namespace HardwareStore.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository productRepository;
    private readonly IValidator<CreateProductRequest> productRequestValidator;

    public ProductService(IProductRepository productRepository, IValidator<CreateProductRequest> productRequestValidator)
    {
        this.productRepository = productRepository;
        this.productRequestValidator = productRequestValidator;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        await productRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var product = Product.Create(request.Name!, request.Code!, request.Description, request.Price!.Value);

        await productRepository.AddAsync(product, cancellationToken);

        return ProductResponse.FromDomain(product);
    }
}

