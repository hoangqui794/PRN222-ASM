using System;
using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH;

namespace EyewearShop.Service.NamTMH;

public class ProductServiceTemp : IProductService
{
    public readonly IProductRepository _productRepository;

    public ProductServiceTemp(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductTriCh>> GetAllAsync() => await _productRepository.GetAllAsync();
}
