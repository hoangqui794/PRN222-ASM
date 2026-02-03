﻿using EyewearShop.Repositories.NamTMH.DBContext;
using EyewearShop.Repositories.NamTMH.Basic;
using Eyeware.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace EyewearShop.Repositories.NamTMH;

public class OrderNamtmhRepository : GenericRepo<OrderNamtmh>, IOrderNamtmhRepository
{
    public OrderNamtmhRepository(PRN222_EYEWEARSHOPContext context) : base(context)
    {
    }

    //getall
    public async Task<List<OrderNamtmh>> GetAllAsync()
    {
        var orderList = await _context.OrderNamtmhs
            .Include(c => c.Customer)
            .Include(c => c.OrderItemNamtmhs)
            .ToListAsync();
        return  orderList;
    }


    //getbyid
        public async Task<OrderNamtmh> GetByIdAsync(int id)
        {
            var orderById = await  _context.OrderNamtmhs
                .Include(c => c.Customer)
                .Include(c => c.OrderItemNamtmhs)
                .FirstOrDefaultAsync(order => order.OrderNamtmhId == id);
           return orderById;
        }
    //searchAsync
    public async Task<List<OrderNamtmh>> searchAsync(string orderNumber)
    {
        var orderSearch = await _context.OrderNamtmhs.Include(order => order.OrderItemNamtmhs)
        .Where(order => order.OrderNumber.Contains(orderNumber)).ToListAsync();
        return orderSearch ?? new List<OrderNamtmh>();
      
    }

    public async Task<List<OrderNamtmh>> searchAsync(int CustomerId)
    {
        var orderSearch = await _context.OrderNamtmhs.Include(order => order.OrderItemNamtmhs)
        .Where(order => order.CustomerId == CustomerId).ToListAsync();
        return orderSearch ?? new List<OrderNamtmh>();  

    }

    public async Task<List<OrderNamtmh>> SearchAsync(string? orderNumber, string? orderStatus, string? paymentStatus)
    {
        var query = _context.OrderNamtmhs
            .Include(c => c.Customer)
            .Include(c => c.OrderItemNamtmhs)
            .AsQueryable();

        if (!string.IsNullOrEmpty(orderNumber))
        {
            query = query.Where(o => o.OrderNumber.Contains(orderNumber));
        }
        if (!string.IsNullOrEmpty(orderStatus))
        {
            query = query.Where(o => o.OrderStatus == orderStatus);
        }
        if (!string.IsNullOrEmpty(paymentStatus))
        {
            query = query.Where(o => o.PaymentStatus == paymentStatus);
        }
        return await query.ToListAsync();
    }

    public async Task<int> CreateAsync(OrderNamtmh orderNamtmh)
    {
        await _context.OrderNamtmhs.AddAsync(orderNamtmh);
        return await _context.SaveChangesAsync();
    }

    public async Task<int> Update(OrderNamtmh orderNamtmh)
    {
        _context.OrderNamtmhs.Update(orderNamtmh);
        return await _context.SaveChangesAsync();

    }

    public async Task<bool> Delete(OrderNamtmh orderNamtmh)
    {
        orderNamtmh.OrderStatus = "Cancelled";
        _context.OrderNamtmhs.Update(orderNamtmh);
        return await _context.SaveChangesAsync() > 0;
    }
}
