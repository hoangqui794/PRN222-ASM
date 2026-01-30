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
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IOrderNamtmhService _orderNamtmhService;
        private readonly IOrderItemNamtmhService _orderItemNamtmhService;
        private readonly UserAccountRepository _userAccountRepository;


        public CreateModel(IOrderNamtmhService orderNamtmhService, IOrderItemNamtmhService orderItemNamtmhService, UserAccountRepository userAccountRepository, IProductService productService)
        {
            _orderNamtmhService = orderNamtmhService;
            _orderItemNamtmhService = orderItemNamtmhService;
            _userAccountRepository = userAccountRepository;
            _productService = productService;
        }

        public async Task<IActionResult> OnGet()
        {
            //
            var users = await _userAccountRepository.GetAllAsync();
            ViewData["CustomerId"] = new SelectList(users, "UserAccountId", "FullName");
            //
            var OrderItemNamtmh = await _orderItemNamtmhService.GetAllAsync();
            ViewData["OrderItemNamtmhs"] = new SelectList(OrderItemNamtmh);
            //
            var productList = await _productService.GetAllAsync();
            ViewData["ProductList"] = new SelectList(productList, "ProductTriChid", "ProductName");
            //

            OrderNamtmh = new()
            {
                CreatedAt = DateTime.Now,
                // CustomerId = 0,
                DiscountAmount = 0,
                OrderItemNamtmhs = new List<OrderItemNamtmh>(),
                OrderStatus = "PENDING",
                PaymentStatus = "PENDING",
                // TotalAmount = 0,
                // UpdatedAt = DateTime.Now,
                // FinalAmount = 0,
                OrderNumber = await GenerateOrderCodeAsync(),
                PaymentMethod = "CASH",
                OrderType = "ONLINE",
                ShippingFee = 0,
                ShippingAddress = "N/A",
                AfterSalesTaiNds = new List<AfterSalesTaiNd>(),
                Customer = null,
                CustomerSupportQuiThs = new List<CustomerSupportQuiTh>(),
                OrderReviewQuiThs = new List<OrderReviewQuiTh>(),
                PrescriptionPhuHns = new List<PrescriptionPhuHn>(),
                ProductReviewMiLtts = new List<ProductReviewMiLtt>(),
                ProductionSonKns = new List<ProductionSonKn>()
            };
            return Page();
        }

        [BindProperty]
        public OrderNamtmh OrderNamtmh { get; set; } = default!;

        public class OrderItemInput
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }

        [BindProperty]
        public List<OrderItemInput> SelectedItems { get; set; } = new List<OrderItemInput>();

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Xử lý tạo OrderItem từ danh sách sản phẩm được chọn
            if (SelectedItems != null && SelectedItems.Any())
            {
                var products = await _productService.GetAllAsync();
                OrderNamtmh.OrderItemNamtmhs = new List<OrderItemNamtmh>();
                decimal totalAmount = 0;

                foreach (var item in SelectedItems)
                {
                    var product = products.FirstOrDefault(p => p.ProductTriChid == item.ProductId);
                    if (product != null && item.Quantity > 0)
                    {
                        var orderItem = new OrderItemNamtmh
                        {
                            ProductTriChid = product.ProductTriChid,
                            Quantity = item.Quantity,
                            UnitPrice = product.Price
                        };
                        OrderNamtmh.OrderItemNamtmhs.Add(orderItem);
                        totalAmount += (product.Price * item.Quantity);
                    }
                }
                OrderNamtmh.TotalAmount = totalAmount;
                OrderNamtmh.FinalAmount = totalAmount - (OrderNamtmh.DiscountAmount ?? 0) + (OrderNamtmh.ShippingFee ?? 0);
            }

            if (!ModelState.IsValid)
            {
                var users = await _userAccountRepository.GetAllAsync();
                ViewData["CustomerId"] = new SelectList(users, "UserAccountId", "FullName");
                var productList = await _productService.GetAllAsync();
                ViewData["ProductList"] = new SelectList(productList, "ProductTriChid", "ProductName");
                return Page();
            }
            var result = await _orderNamtmhService.CreateAsync(OrderNamtmh);
            if (result > 0)
            {
                return RedirectToPage("./Index");
            }
            else
                return Page();
        }

        private async Task<string> GenerateOrderCodeAsync()
        {
            var currentYear = DateTime.Now.Year;
            var orders = await _orderNamtmhService.GetAllAsync();

            var lastOrderNumber = orders
                .Where(o => o.CreatedAt.Value.Year == currentYear && o.OrderNumber.StartsWith($"ORD-{currentYear}-"))
                .Select(o =>
                {
                    var parts = o.OrderNumber.Split('-');
                    _ = int.TryParse(parts.LastOrDefault(), out var number);
                    return number;
                })
                .DefaultIfEmpty(0)
                .Max();

            var nextId = lastOrderNumber + 1;
            return $"ORD-{currentYear}-{nextId:D3}";
        }
    }
}
