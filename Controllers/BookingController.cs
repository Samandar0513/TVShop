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
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public BookingController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Booking/Index
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var bookings = await _context.Bookings
                .Include(b => b.Television)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // GET: Booking/Create/5
        public async Task<IActionResult> Create(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var television = await _context.Televisions.FindAsync(id);
            if (television == null || !television.IsAvailable || television.StockQuantity < 1)
            {
                TempData["Error"] = "Bu televizor mavjud emas!";
                return RedirectToAction("Index", "TV");
            }

            var depositPercentage = _configuration.GetValue<int>("AppSettings:DefaultDepositPercentage", 20);
            var depositAmount = television.Price * depositPercentage / 100;

            ViewBag.DepositPercentage = depositPercentage;
            ViewBag.DepositAmount = depositAmount;
            ViewBag.RemainingAmount = television.Price - depositAmount;
            ViewBag.MaxBookingDays = _configuration.GetValue<int>("AppSettings:MaxBookingDays", 7);

            return View(television);
        }

        // POST: Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int televisionId, int bookingDays, decimal depositAmount, string notes)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var television = await _context.Televisions.FindAsync(televisionId);
            if (television == null || !television.IsAvailable || television.StockQuantity < 1)
            {
                TempData["Error"] = "Bu televizor mavjud emas!";
                return RedirectToAction("Index", "TV");
            }

            var maxBookingDays = _configuration.GetValue<int>("AppSettings:MaxBookingDays", 7);
            if (bookingDays < 1 || bookingDays > maxBookingDays)
            {
                TempData["Error"] = $"Bron muddati 1 dan {maxBookingDays} kungacha bo'lishi kerak!";
                return RedirectToAction("Create", new { id = televisionId });
            }

            var minDeposit = television.Price * 10 / 100;
            var maxDeposit = television.Price * 50 / 100;

            if (depositAmount < minDeposit || depositAmount > maxDeposit)
            {
                TempData["Error"] = $"Oldindan to'lov {PriceFormatter.FormatPrice(minDeposit)} dan {PriceFormatter.FormatPrice(maxDeposit)} gacha bo'lishi kerak!";
                return RedirectToAction("Create", new { id = televisionId });
            }

            var booking = new Booking
            {
                UserId = userId,
                TelevisionId = televisionId,
                BookingCode = CodeGenerator.GenerateBookingCode(),
                TVPrice = television.Price,
                DepositAmount = depositAmount,
                RemainingAmount = television.Price - depositAmount,
                BookingDate = DateTime.Now,
                ExpiryDate = DateHelper.CalculateExpiryDate(bookingDays),
                Status = "Pending",
                Notes = notes,
                CreatedAt = DateTime.Now
            };

            _context.Bookings.Add(booking);
            television.StockQuantity -= 1;
            _context.Update(television);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Televizor muvaffaqiyatli bronlandi! Bron kodi: {booking.BookingCode}";
            return RedirectToAction("Details", new { id = booking.Id });
        }

        // GET: Booking/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var booking = await _context.Bookings
                .Include(b => b.Television)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Booking/CompleteBooking/5 - ASOSIY TUZATISH
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteBooking(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var booking = await _context.Bookings
                .Include(b => b.Television)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null)
            {
                TempData["Error"] = "Bron topilmadi!";
                return RedirectToAction("Index");
            }

            if (booking.Status != "Pending")
            {
                TempData["Error"] = "Bu bron allaqachon yakunlangan yoki bekor qilingan!";
                return RedirectToAction("Details", new { id = id });
            }

            if (booking.IsExpired)
            {
                TempData["Error"] = "Bron muddati tugagan!";
                return RedirectToAction("Details", new { id = id });
            }

            // TUZATISH: Avval Order yaratish va saqlash
            var order = new Order
            {
                UserId = userId,
                OrderNumber = CodeGenerator.GenerateOrderNumber(),
                TotalAmount = booking.RemainingAmount,
                PaidAmount = booking.RemainingAmount,
                RemainingAmount = 0,
                PaymentType = "Full",
                OrderStatus = "Processing",
                PaymentStatus = "Paid",
                ShippingAddress = booking.User.Address ?? "",
                PhoneNumber = booking.User.PhoneNumber,
                OrderNotes = $"Brondan yakunlandi. Bron kodi: {booking.BookingCode}",
                OrderDate = DateTime.Now,
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);

            // MUHIM: Order ni saqlash va Id olish
            await _context.SaveChangesAsync();

            // Endi OrderItem yaratish (Order.Id mavjud)
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                TelevisionId = booking.TelevisionId,
                Quantity = 1,
                UnitPrice = booking.TVPrice,
                TotalPrice = booking.TVPrice
            };

            _context.OrderItems.Add(orderItem);

            // Payment yaratish
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentNumber = CodeGenerator.GeneratePaymentNumber(),
                Amount = booking.RemainingAmount,
                PaymentMethod = "Cash",
                PaymentStatus = "Success",
                PaymentDate = DateTime.Now,
                Notes = $"Bron qolgan to'lovi. Bron kodi: {booking.BookingCode}",
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);

            // Bronni yakunlash
            booking.Status = "Completed";
            booking.CompletedAt = DateTime.Now;
            _context.Update(booking);

            // Barcha o'zgarishlarni saqlash
            await _context.SaveChangesAsync();

            TempData["Success"] = "Bron muvaffaqiyatli yakunlandi! Buyurtma yaratildi.";
            return RedirectToAction("Details", "Order", new { id = order.Id });
        }

        // POST: Booking/CancelBooking/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var booking = await _context.Bookings
                .Include(b => b.Television)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null)
            {
                TempData["Error"] = "Bron topilmadi!";
                return RedirectToAction("Index");
            }

            if (booking.Status != "Pending")
            {
                TempData["Error"] = "Bu bron allaqachon yakunlangan yoki bekor qilingan!";
                return RedirectToAction("Details", new { id = id });
            }

            booking.Status = "Cancelled";
            _context.Update(booking);

            booking.Television.StockQuantity += 1;
            _context.Update(booking.Television);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Bron bekor qilindi. Deposit pul sizga qaytariladi.";
            return RedirectToAction("Index");
        }

        // GET: Booking/CheckExpired
        public async Task<IActionResult> CheckExpired()
        {
            var expiredBookings = await _context.Bookings
                .Include(b => b.Television)
                .Where(b => b.Status == "Pending" && b.ExpiryDate < DateTime.Now)
                .ToListAsync();

            foreach (var booking in expiredBookings)
            {
                booking.Status = "Expired";
                _context.Update(booking);

                booking.Television.StockQuantity += 1;
                _context.Update(booking.Television);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, expiredCount = expiredBookings.Count });
        }
    }
}