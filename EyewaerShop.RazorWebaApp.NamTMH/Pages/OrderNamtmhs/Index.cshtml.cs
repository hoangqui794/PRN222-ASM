﻿using Microsoft.AspNetCore.Mvc.RazorPages;
using Eyeware.Entities.Models;
using EyewearShop.Service.NamTMH;
using Microsoft.AspNetCore.Authorization;

namespace EyewaerShop.RazorWebaApp.NamTMH.Pages.OrderNamtmhs
{
    [Authorize(Roles = "Admin")]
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

        public async Task OnGetAsync()
        {
            OrderNamtmh = await _orderNamtmhService.GetAllAsync();
        }
    }
}
