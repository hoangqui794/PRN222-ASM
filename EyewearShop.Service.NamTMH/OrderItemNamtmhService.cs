using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH;

namespace EyewearShop.Service.NamTMH;

public class OrderItemNamtmhService : IOrderItemNamtmhService
{
    private readonly IOrderItemNamtmhRepository _orderItemNamtmhRepository;

    public OrderItemNamtmhService(IOrderItemNamtmhRepository orderItemNamtmhRepository)
    {
        _orderItemNamtmhRepository = orderItemNamtmhRepository;
    }

    public async Task<List<OrderItemNamtmh>> GetAllAsync() => await _orderItemNamtmhRepository.GetAllAsync();
}