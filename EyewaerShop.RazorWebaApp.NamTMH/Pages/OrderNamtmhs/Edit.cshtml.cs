
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Eyeware.Entities.Models;
using EyewearShop.Service.NamTMH;
using EyewearShop.Repositories.NamTMH;
using Microsoft.AspNetCore.Authorization;

namespace EyewaerShop.RazorWebaApp.NamTMH.Pages.OrderNamtmhs
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly IOrderNamtmhService _orderNamtmhService;
        private readonly UserAccountRepository _userAccountRepository;

        public EditModel(IOrderNamtmhService orderNamtmhService, UserAccountRepository userAccountRepository)
        {
            _orderNamtmhService = orderNamtmhService;
            _userAccountRepository = userAccountRepository;
        }

        [BindProperty]
        public OrderNamtmh OrderNamtmh { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordernamtmh =  await _orderNamtmhService.GetByIdAsync(id.Value);
            if (ordernamtmh == null)
            {
                return NotFound();
            }
            OrderNamtmh = ordernamtmh;
            var users = await _userAccountRepository.GetAllAsync();
            ViewData["CustomerId"] = new SelectList(users, "UserAccountId", "FullName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var users = await _userAccountRepository.GetAllAsync();
                ViewData["CustomerId"] = new SelectList(users, "UserAccountId", "FullName");
                return Page();
            }

            var orderToUpdate = await _orderNamtmhService.GetByIdAsync(OrderNamtmh.OrderNamtmhId);
            if (orderToUpdate == null)
            {
                return NotFound();
            }

            orderToUpdate.OrderStatus = OrderNamtmh.OrderStatus;
            orderToUpdate.PaymentStatus = OrderNamtmh.PaymentStatus;
            orderToUpdate.PaymentMethod = OrderNamtmh.PaymentMethod;
            orderToUpdate.ShippingAddress = OrderNamtmh.ShippingAddress;
            orderToUpdate.ShippingFee = OrderNamtmh.ShippingFee;
            orderToUpdate.DiscountAmount = OrderNamtmh.DiscountAmount;
            orderToUpdate.FinalAmount = orderToUpdate.TotalAmount - (orderToUpdate.DiscountAmount ?? 0) + (orderToUpdate.ShippingFee ?? 0);
            orderToUpdate.UpdatedAt = DateTime.Now;

            await _orderNamtmhService.Update(orderToUpdate);

            return RedirectToPage("./Index");
        }
    }
}
