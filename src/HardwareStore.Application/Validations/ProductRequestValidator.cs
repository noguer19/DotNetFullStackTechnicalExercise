using FluentValidation;
using HardwareStore.Application.Interfaces;
using HardwareStore.Application.Products;

namespace HardwareStore.Application.Validations;

public abstract class ProductRequestValidator<T> : AbstractValidator<T>
    where T : IProductRequest
{
    protected ProductRequestValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MinimumLength(4)
            .WithMessage("Product name must be at least 4 characters long.");

        RuleFor(p => p.Code)
            .NotEmpty()
            .WithMessage("Product code is required.")
            .MinimumLength(6)
            .WithMessage("Product code must be at least 6 characters long.");

        RuleFor(p => p.Price)
            .NotNull()
            .WithMessage("Product price is required.")
            .GreaterThan(0)
            .WithMessage("Product price must be a positive value.");
    }
}

public class CreateProductRequestValidator : ProductRequestValidator<CreateProductRequest>
{
}

public class UpdateProductRequestValidator : ProductRequestValidator<UpdateProductRequest>
{
}

