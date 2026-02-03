using System;
using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH;

namespace EyewearShop.Service.NamTMH;

public class OrderNamtmhService : IOrderNamtmhService
{
    private readonly IOrderNamtmhRepository _orderNamtmhRepository;

    public OrderNamtmhService(IOrderNamtmhRepository orderNamtmhRepository)
    {
        _orderNamtmhRepository = orderNamtmhRepository;
    }

    public async Task<int> CreateAsync(OrderNamtmh orderNamtmh)
    {
        // Tính toán lại TotalAmount dựa trên danh sách OrderItems để đảm bảo chính xác
        if (orderNamtmh.OrderItemNamtmhs != null)
        {
            decimal total = 0;
            foreach (var item in orderNamtmh.OrderItemNamtmhs)
            {
                total += item.UnitPrice  * item.Quantity;
            }
            orderNamtmh.TotalAmount = total;
            orderNamtmh.FinalAmount = total - (orderNamtmh.DiscountAmount ?? 0) + (orderNamtmh.ShippingFee ?? 0);
        }
        return await _orderNamtmhRepository.CreateAsync(orderNamtmh);
    }



    public async Task<List<OrderNamtmh>> GetAllAsync() => await _orderNamtmhRepository.GetAllAsync();
    
    public async Task<OrderNamtmh> GetByIdAsync(int id) => await _orderNamtmhRepository.GetByIdAsync(id);

    public  async Task<int> Update(OrderNamtmh orderNamtmh) => await _orderNamtmhRepository.Update(orderNamtmh);

    public async Task<bool> Delete(OrderNamtmh orderNamtmh) => await _orderNamtmhRepository.Delete(orderNamtmh);

    public async Task<List<OrderNamtmh>> SearchAsync(string? orderNumber, string? orderStatus, string? paymentStatus)
    {
        return await _orderNamtmhRepository.SearchAsync(orderNumber, orderStatus, paymentStatus);
    }

}
