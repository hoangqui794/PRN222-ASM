using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Eyeware.Entities.Models;
using EyewearShop.Repositories.NamTMH.DBContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using EyewearShop.Service.NamTMH;

namespace EyewaerShop.RazorWebaApp.NamTMH.Pages.OrderNamtmhs
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly IOrderNamtmhService _orderNamtmhService;


        public DeleteModel(IOrderNamtmhService orderNamtmhService)
        {
            _orderNamtmhService = orderNamtmhService;
        }

        [BindProperty]
        public OrderNamtmh OrderNamtmh { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordernamtmh = await _orderNamtmhService.GetByIdAsync(id.Value);

            if (ordernamtmh == null)
            {
                return NotFound();
            }
            else
            {
                OrderNamtmh = ordernamtmh;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordernamtmh = await _orderNamtmhService.GetByIdAsync(id.Value);
            if (ordernamtmh != null)
            {
                OrderNamtmh = ordernamtmh;
                await _orderNamtmhService.Delete(OrderNamtmh);
            }

            return RedirectToPage("./Index");
        }
    }
}
