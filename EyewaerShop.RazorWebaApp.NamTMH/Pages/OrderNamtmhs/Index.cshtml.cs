﻿using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Eyeware.Entities.Models;
using EyewearShop.Service.NamTMH;
using Microsoft.AspNetCore.Authorization;

namespace EyewaerShop.RazorWebaApp.NamTMH.Pages.OrderNamtmhs
{
    [Authorize(Roles = "Admin, Customer")]
    public class IndexModel : PageModel
    {
        //private readonly EyewearShop.Repositories.NamTMH.DBContext.PRN222_EYEWEARSHOPContext _context;
        private readonly IOrderNamtmhService _orderNamtmhService;

        //public IndexModel(EyewearShop.Repositories.NamTMH.DBContext.PRN222_EYEWEARSHOPContext context)
        //{
        //    _context = context;
        //}

        public IndexModel(IOrderNamtmhService orderNamtmhService)
        {
            _orderNamtmhService = orderNamtmhService;
        }

        public IList<OrderNamtmh> OrderNamtmh { get;set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchOrderNumber { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchOrderStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchPaymentStatus { get; set; }

        public async Task OnGetAsync()
        {
            OrderNamtmh = await _orderNamtmhService.SearchAsync(SearchOrderNumber, SearchOrderStatus, SearchPaymentStatus);
        }
    }
}
