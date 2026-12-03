using HardwareStore.Application.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace HardwareStore.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
}

