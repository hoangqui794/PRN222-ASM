using System;
using Eyeware.Entities.Models;

namespace EyewearShop.Repositories.NamTMH;

public interface IProductRepository
{
    public Task<List<ProductTriCh>> GetAllAsync();
}
