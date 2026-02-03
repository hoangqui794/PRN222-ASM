using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Eyeware.Entities.Models;
using EyewearShop.Service.NamTMH;
using Microsoft.AspNetCore.Authorization;

namespace EyewaerShop.RazorWebaApp.NamTMH.Pages.OrderNamtmhs
{
    [Authorize(Roles = "Admin, Customer")]
    public class DetailsModel : PageModel
    {
        private readonly IOrderNamtmhService _orderNamtmhService;


        public DetailsModel(IOrderNamtmhService orderNamtmhService)
        {
            _orderNamtmhService = orderNamtmhService;
        }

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
    }
}
