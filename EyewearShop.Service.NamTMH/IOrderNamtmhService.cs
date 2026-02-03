using Eyeware.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyewearShop.Service.NamTMH
{
    public interface IOrderNamtmhService
    {
        Task<int> CreateAsync(OrderNamtmh orderNamtmh);
        Task<bool> Delete(OrderNamtmh orderNamtmh);

        Task<List<OrderNamtmh>> GetAllAsync();
        Task<OrderNamtmh> GetByIdAsync(int id);

        Task<int> Update(OrderNamtmh orderNamtmh);

        Task<List<OrderNamtmh>> SearchAsync(string? orderNumber, string? orderStatus, string? paymentStatus);

    }
}
