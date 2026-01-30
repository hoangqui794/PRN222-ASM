using Eyeware.Entities.Models;

namespace EyewearShop.Service.NamTMH
{
    public interface IOrderItemNamtmhService
    {
        Task<List<OrderItemNamtmh>> GetAllAsync();
    }
}
