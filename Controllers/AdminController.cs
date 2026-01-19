using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TVShop.Data;
using TVShop.Helpers;
using TVShop.Models;

namespace TVShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Statistika
            ViewBag.TotalUsers = await _context.Users.CountAsync(u => u.Role == "User");
            ViewBag.TotalTVs = await _context.Televisions.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalBookings = await _context.Bookings.CountAsync();

            ViewBag.PendingOrders = await _context.Orders.CountAsync(o => o.OrderStatus == "Pending");
            ViewBag.ActiveBookings = await _context.Bookings.CountAsync(b => b.Status == "Pending");

            ViewBag.TotalRevenue = await _context.Payments
                .Where(p => p.PaymentStatus == "Success")
                .SumAsync(p => p.Amount);

            // So'nggi buyurtmalar
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentOrders = recentOrders;

            return View();
        }

        // ==================== TV MANAGEMENT ====================

        // GET: Admin/TVs
        public async Task<IActionResult> TVs(string search)
        {
            var query = _context.Televisions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(t =>
                    t.Brand.ToLower().Contains(search) ||
                    t.ModelName.ToLower().Contains(search));
            }

            var televisions = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
            ViewBag.Search = search;

            return View(televisions);
        }

        // GET: Admin/CreateTV
        public IActionResult CreateTV()
        {
            return View();
        }

        // POST: Admin/CreateTV
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTV(Television model, IFormFile? imageFile)
        {
            if (string.IsNullOrWhiteSpace(model.Brand) || string.IsNullOrWhiteSpace(model.ModelName))
            {
                TempData["Error"] = "Brand va Model nomini kiriting!";
                return View(model);
            }

            if (model.Price <= 0)
            {
                TempData["Error"] = "Narx 0 dan katta bo'lishi kerak!";
                return View(model);
            }

            // Rasm yuklash
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "img", "tvs");
                    var fileName = await FileUploadHelper.UploadImageAsync(imageFile, uploadsFolder);
                    model.ImageUrl = $"/img/tvs/{fileName}";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Rasm yuklashda xatolik: {ex.Message}";
                    return View(model);
                }
            }

            model.CreatedAt = DateTime.Now;
            _context.Televisions.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Televizor muvaffaqiyatli qo'shildi!";
            return RedirectToAction("TVs");
        }

        // GET: Admin/EditTV/5
        public async Task<IActionResult> EditTV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var television = await _context.Televisions.FindAsync(id);
            if (television == null)
            {
                return NotFound();
            }

            return View(television);
        }

        // POST: Admin/EditTV/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTV(int id, Television model, IFormFile? imageFile)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var television = await _context.Televisions.FindAsync(id);
            if (television == null)
            {
                return NotFound();
            }

            // Rasm yangilash
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    // Eski rasmni o'chirish
                    if (!string.IsNullOrWhiteSpace(television.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(_environment.WebRootPath, television.ImageUrl.TrimStart('/'));
                        FileUploadHelper.DeleteImage(oldImagePath);
                    }

                    // Yangi rasm yuklash
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "img", "tvs");
                    var fileName = await FileUploadHelper.UploadImageAsync(imageFile, uploadsFolder);
                    television.ImageUrl = $"/img/tvs/{fileName}";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Rasm yuklashda xatolik: {ex.Message}";
                    return View(model);
                }
            }

            // Ma'lumotlarni yangilash
            television.Brand = model.Brand;
            television.ModelName = model.ModelName;
            television.ScreenSize = model.ScreenSize;
            television.Resolution = model.Resolution;
            television.SmartTV = model.SmartTV;
            television.Price = model.Price;
            television.DiscountPrice = model.DiscountPrice;
            television.StockQuantity = model.StockQuantity;
            television.Description = model.Description;
            television.IsAvailable = model.IsAvailable;
            television.IsFeatured = model.IsFeatured;
            television.HDRSupport = model.HDRSupport;
            television.RefreshRate = model.RefreshRate;
            television.HDMIPorts = model.HDMIPorts;
            television.USBPorts = model.USBPorts;

            _context.Update(television);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Televizor muvaffaqiyatli yangilandi!";
            return RedirectToAction("TVs");
        }

        // POST: Admin/DeleteTV/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTV(int id)
        {
            var television = await _context.Televisions.FindAsync(id);
            if (television == null)
            {
                TempData["Error"] = "Televizor topilmadi!";
                return RedirectToAction("TVs");
            }

            // Rasmni o'chirish
            if (!string.IsNullOrWhiteSpace(television.ImageUrl))
            {
                var imagePath = Path.Combine(_environment.WebRootPath, television.ImageUrl.TrimStart('/'));
                FileUploadHelper.DeleteImage(imagePath);
            }

            _context.Televisions.Remove(television);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Televizor o'chirildi!";
            return RedirectToAction("TVs");
        }

        // ==================== ORDER MANAGEMENT ====================

        // GET: Admin/Orders
        public async Task<IActionResult> Orders(string status)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.OrderStatus == status);
            }

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            ViewBag.Status = status;

            return View(orders);
        }

        // GET: Admin/OrderDetails/5
        public async Task<IActionResult> OrderDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Television)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Admin/UpdateOrderStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                TempData["Error"] = "Buyurtma topilmadi!";
                return RedirectToAction("Orders");
            }

            order.OrderStatus = status;

            if (status == "Delivered")
            {
                order.DeliveredDate = DateTime.Now;
            }

            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Buyurtma holati yangilandi!";
            return RedirectToAction("OrderDetails", new { id = id });
        }

        // ==================== BOOKING MANAGEMENT ====================

        // GET: Admin/Bookings
        public async Task<IActionResult> Bookings(string status)
        {
            var query = _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Television)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(b => b.Status == status);
            }

            var bookings = await query.OrderByDescending(b => b.BookingDate).ToListAsync();
            ViewBag.Status = status;

            return View(bookings);
        }

        // GET: Admin/BookingDetails/5
        public async Task<IActionResult> BookingDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Television)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // ==================== USER MANAGEMENT ====================

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Where(u => u.Role == "User")
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(users);
        }

        // POST: Admin/ToggleUserStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null || user.Role == "Admin")
            {
                TempData["Error"] = "Foydalanuvchi topilmadi!";
                return RedirectToAction("Users");
            }

            user.IsActive = !user.IsActive;
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Foydalanuvchi {(user.IsActive ? "faollashtirildi" : "bloklandi")}!";
            return RedirectToAction("Users");
        }

        // ==================== CONTACT MANAGEMENT ====================

        // GET: Admin/Contacts
        public async Task<IActionResult> Contacts()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            // O'qilmagan xabarlar sonini ViewBag ga qo'shish (layout uchun)
            ViewBag.UnreadMessagesCount = await _context.ContactMessages
                .CountAsync(m => !m.IsRead);

            return View(messages);
        }

        // GET: Admin/ContactDetails/5
        public async Task<IActionResult> ContactDetails(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
                return NotFound();

            // Xabarni o'qilgan deb belgilash
            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }

        // POST: Admin/DeleteContact/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
            {
                TempData["Error"] = "Xabar topilmadi!";
                return RedirectToAction("Contacts");
            }

            _context.ContactMessages.Remove(message);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabar o'chirildi!";
            return RedirectToAction("Contacts");
        }

        // POST: Admin/MarkAsRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
            {
                TempData["Error"] = "Xabar topilmadi!";
                return RedirectToAction("Contacts");
            }

            message.IsRead = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabar o'qilgan deb belgilandi!";
            return RedirectToAction("Contacts");
        }
    }
}