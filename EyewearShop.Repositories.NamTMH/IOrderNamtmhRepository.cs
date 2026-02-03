using System;
using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH.Basic;

namespace EyewearShop.Repositories.NamTMH;

public interface IOrderNamtmhRepository
{

    public Task<List<OrderNamtmh>> GetAllAsync();

    public  Task<OrderNamtmh> GetByIdAsync(int id);

    public Task<List<OrderNamtmh>> searchAsync(int CustomerId);

    public Task<List<OrderNamtmh>> SearchAsync(string? orderNumber, string? orderStatus, string? paymentStatus);

    public Task<int> CreateAsync(OrderNamtmh orderNamtmh);

    public Task<int> Update(OrderNamtmh orderNamtmh);
    Task<bool> Delete(OrderNamtmh orderNamtmh);
}
