using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TVShop.Data;
using TVShop.Helpers;
using TVShop.Models;

namespace TVShop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public OrderController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Order/Index - Mening buyurtmalarim
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Television)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: Order/Details/5 - Buyurtma tafsilotlari
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Television)
                .Include(o => o.Payments)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Order/CreateFromCart - Savatdan buyurtma yaratish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromCart(string shippingAddress, string phoneNumber, string paymentType, int? installmentMonths)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Savatchani olish
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Television)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Savatingiz bo'sh!";
                return RedirectToAction("Index", "Cart");
            }

            // Validatsiya
            if (string.IsNullOrWhiteSpace(shippingAddress))
            {
                TempData["Error"] = "Yetkazib berish manzilini kiriting!";
                return RedirectToAction("Checkout", "Cart");
            }

            if (string.IsNullOrWhiteSpace(phoneNumber) || !ValidationHelper.IsValidPhoneNumber(phoneNumber))
            {
                TempData["Error"] = "To'g'ri telefon raqamini kiriting!";
                return RedirectToAction("Checkout", "Cart");
            }

            // PaymentType tekshirish
            if (paymentType != "Full" && paymentType != "Installment")
            {
                TempData["Error"] = "To'lov turini tanlang!";
                return RedirectToAction("Checkout", "Cart");
            }

            // Stock tekshirish
            foreach (var item in cart.CartItems)
            {
                if (item.Television.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"{item.Television.Brand} {item.Television.ModelName} uchun yetarli miqdor yo'q!";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Jami summa
            decimal totalAmount = cart.TotalAmount;

            // Bo'lib-bo'lib to'lash
            decimal paidAmount = 0;
            decimal monthlyPayment = 0;

            if (paymentType == "Installment")
            {
                var allowedMonths = _configuration.GetSection("AppSettings:InstallmentOptions").Get<int[]>();
                if (installmentMonths == null || !allowedMonths.Contains(installmentMonths.Value))
                {
                    TempData["Error"] = "Bo'lib-bo'lib to'lash muddatini to'g'ri tanlang!";
                    return RedirectToAction("Checkout", "Cart");
                }

                // Minimum summa
                var minAmount = _configuration.GetValue<decimal>("AppSettings:MinInstallmentAmount", 5000000);
                if (totalAmount < minAmount)
                {
                    TempData["Error"] = $"Bo'lib-bo'lib to'lash uchun minimum summa: {PriceFormatter.FormatPrice(minAmount)}";
                    return RedirectToAction("Checkout", "Cart");
                }

                // Birinchi to'lov (20%)
                paidAmount = totalAmount * 0.2m;
                monthlyPayment = PriceFormatter.CalculateMonthlyPayment(totalAmount - paidAmount, installmentMonths.Value);
            }
            else
            {
                // To'liq to'lash
                paidAmount = totalAmount;
            }

            // Order yaratish
            var order = new Order
            {
                UserId = userId,
                OrderNumber = CodeGenerator.GenerateOrderNumber(),
                TotalAmount = totalAmount,
                PaidAmount = paidAmount,
                RemainingAmount = totalAmount - paidAmount,
                PaymentType = paymentType,
                OrderStatus = "Pending",
                PaymentStatus = paymentType == "Full" ? "Paid" : "Partial",
                ShippingAddress = shippingAddress,
                PhoneNumber = phoneNumber,
                OrderDate = DateTime.Now,
                InstallmentMonths = installmentMonths,
                MonthlyPayment = paymentType == "Installment" ? monthlyPayment : null,
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Order items yaratish
            foreach (var cartItem in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    TelevisionId = cartItem.TelevisionId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice,
                    TotalPrice = cartItem.SubTotal
                };
                _context.OrderItems.Add(orderItem);

                // Stock kamaytirish
                cartItem.Television.StockQuantity -= cartItem.Quantity;
                _context.Update(cartItem.Television);
            }

            // Birinchi to'lovni yaratish
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentNumber = CodeGenerator.GeneratePaymentNumber(),
                Amount = paidAmount,
                PaymentMethod = "Cash", // Default
                PaymentStatus = "Success",
                PaymentDate = DateTime.Now,
                Notes = paymentType == "Full" ? "To'liq to'lov" : "Birinchi to'lov (20%)",
                IsInstallment = paymentType == "Installment",
                InstallmentNumber = paymentType == "Installment" ? 1 : null,
                CreatedAt = DateTime.Now
            };
            _context.Payments.Add(payment);

            // Savatni tozalash
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Buyurtma muvaffaqiyatli yaratildi! Buyurtma raqami: {order.OrderNumber}";
            return RedirectToAction("Details", new { id = order.Id });
        }

        // POST: Order/MakePayment/5 - Bo'lib-bo'lib to'lash uchun to'lov qilish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakePayment(int orderId, decimal amount, string paymentMethod)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var order = await _context.Orders
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                TempData["Error"] = "Buyurtma topilmadi!";
                return RedirectToAction("Index");
            }

            if (order.PaymentStatus == "Paid")
            {
                TempData["Error"] = "Bu buyurtma to'liq to'langan!";
                return RedirectToAction("Details", new { id = orderId });
            }

            if (amount <= 0 || amount > order.RemainingAmount)
            {
                TempData["Error"] = "To'lov summasi noto'g'ri!";
                return RedirectToAction("Details", new { id = orderId });
            }

            // To'lov yaratish
            var installmentNumber = order.Payments.Count(p => p.IsInstallment) + 1;

            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentNumber = CodeGenerator.GeneratePaymentNumber(),
                Amount = amount,
                PaymentMethod = paymentMethod,
                PaymentStatus = "Success",
                PaymentDate = DateTime.Now,
                Notes = $"{installmentNumber}-to'lov",
                IsInstallment = true,
                InstallmentNumber = installmentNumber,
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);

            // Order ni yangilash
            order.PaidAmount += amount;
            order.RemainingAmount -= amount;

            if (order.RemainingAmount <= 0)
            {
                order.PaymentStatus = "Paid";
                order.OrderStatus = "Processing";
            }
            else
            {
                order.PaymentStatus = "Partial";
            }

            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "To'lov muvaffaqiyatli amalga oshirildi!";
            return RedirectToAction("Details", new { id = orderId });
        }

        // POST: Order/CancelOrder/5 - Buyurtmani bekor qilish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Television)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                TempData["Error"] = "Buyurtma topilmadi!";
                return RedirectToAction("Index");
            }

            if (order.OrderStatus != "Pending")
            {
                TempData["Error"] = "Bu buyurtmani bekor qilib bo'lmaydi!";
                return RedirectToAction("Details", new { id = id });
            }

            // Buyurtmani bekor qilish
            order.OrderStatus = "Cancelled";
            _context.Update(order);

            // Stock ni qaytarish
            foreach (var item in order.OrderItems)
            {
                item.Television.StockQuantity += item.Quantity;
                _context.Update(item.Television);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Buyurtma bekor qilindi!";
            return RedirectToAction("Index");
        }
    }
}