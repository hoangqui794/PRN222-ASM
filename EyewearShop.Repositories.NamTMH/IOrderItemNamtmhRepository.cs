using Eyeware.Entities.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyewearShop.Repositories.NamTMH
{
    public interface IOrderItemNamtmhRepository
    {
        List<OrderItemNamtmh> GetAll();
        Task<List<OrderItemNamtmh>> GetAllAsync();
        void Create(OrderItemNamtmh entity);
        Task<int> CreateAsync(OrderItemNamtmh entity);
        void Update(OrderItemNamtmh entity);
        Task<int> UpdateAsync(OrderItemNamtmh entity);
        bool Remove(OrderItemNamtmh entity);
        Task<bool> RemoveAsync(OrderItemNamtmh entity);
        OrderItemNamtmh GetById(int id);
        Task<OrderItemNamtmh> GetByIdAsync(int id);
        OrderItemNamtmh GetById(string code);
        Task<OrderItemNamtmh> GetByIdAsync(string code);
        OrderItemNamtmh GetById(Guid code);
        Task<OrderItemNamtmh> GetByIdAsync(Guid code);
        void PrepareCreate(OrderItemNamtmh entity);
        void PrepareUpdate(OrderItemNamtmh entity);
        void PrepareRemove(OrderItemNamtmh entity);
        int Save();
        Task<int> SaveAsync();
    }
}
