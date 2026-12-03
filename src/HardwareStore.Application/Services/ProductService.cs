using FluentValidation;
using HardwareStore.Application.Interfaces;
using HardwareStore.Application.Products;
using HardwareStore.Domain.Models;

namespace HardwareStore.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository productRepository;
    private readonly IValidator<CreateProductRequest> productRequestValidator;
    private readonly IValidator<UpdateProductRequest> updateRequestValidator;

    public ProductService(IProductRepository productRepository, IValidator<CreateProductRequest> productRequestValidator, 
        IValidator<UpdateProductRequest> updateRequestValidator)
    {
        this.productRepository = productRepository;
        this.productRequestValidator = productRequestValidator;
        this.updateRequestValidator = updateRequestValidator;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        await productRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var product = Product.Create(request.Name!, request.Code!, request.Description, request.Price!.Value);

        await productRepository.AddAsync(product, cancellationToken);

        return ProductResponse.FromDomain(product);
    }

    public async Task<ProductResponse> UpdateAsync(string id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        await updateRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await productRepository.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException("Product not found for ProductId: " + id);

        product.Update(request.Name!, request.Code!, request.Description!, request.Price!.Value);

        await productRepository.UpdateAsync(product, cancellationToken);
        return ProductResponse.FromDomain(product);
    }
}

