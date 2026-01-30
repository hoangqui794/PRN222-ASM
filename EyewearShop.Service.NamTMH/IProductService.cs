using System;
using Eyeware.Entities.Models;

namespace EyewearShop.Service.NamTMH;

public interface IProductService
{
    public Task<List<ProductTriCh>> GetAllAsync();
}
