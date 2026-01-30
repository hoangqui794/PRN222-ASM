using System;
using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH.Basic;
using EyewearShop.Repositories.NamTMH.DBContext;
using Microsoft.EntityFrameworkCore;

namespace EyewearShop.Repositories.NamTMH;

public class ProductRepositoryTemp : GenericRepo<ProductTriCh>, IProductRepository
{
    public ProductRepositoryTemp(PRN222_EYEWEARSHOPContext context) : base(context)
    {
    }

    public async Task<List<ProductTriCh>> GetAllAsync()
    {
        return await _context.ProductTriChes.ToListAsync();
    }

        
}
