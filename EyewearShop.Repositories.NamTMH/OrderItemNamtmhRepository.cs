using EyewearShop.Repositories.NamTMH.DBContext;
using EyewearShop.Repositories.NamTMH.Basic;
using Eyeware.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EyewearShop.Repositories.NamTMH;

public class OrderItemNamtmhRepository : GenericRepo<OrderItemNamtmh>, IOrderItemNamtmhRepository
{
    public OrderItemNamtmhRepository(PRN222_EYEWEARSHOPContext  context) : base(context)
    {
    }

    public async Task<List<OrderItemNamtmh>> GetAllAsync()
    {
        return await _context.OrderItemNamtmhs.ToListAsync();
    }
}
