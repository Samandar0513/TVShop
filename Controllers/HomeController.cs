using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TVShop.Data;
using TVShop.Models;

namespace TVShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            // Featured TV lar (Asosiy sahifada ko'rsatiladi)
            var featuredTVs = await _context.Televisions
                .Where(t => t.IsFeatured && t.IsAvailable && t.StockQuantity > 0)
                .OrderByDescending(t => t.CreatedAt)
                .Take(4)
                .ToListAsync();

            // Eng yangi TV lar
            var latestTVs = await _context.Televisions
                .Where(t => t.IsAvailable && t.StockQuantity > 0)
                .OrderByDescending(t => t.CreatedAt)
                .Take(8)
                .ToListAsync();

            // Chegirmali TV lar
            var discountTVs = await _context.Televisions
                .Where(t => t.IsAvailable && t.StockQuantity > 0 && t.DiscountPrice != null)
                .OrderByDescending(t => t.CreatedAt)
                .Take(4)
                .ToListAsync();

            ViewBag.FeaturedTVs = featuredTVs;
            ViewBag.LatestTVs = latestTVs;
            ViewBag.DiscountTVs = discountTVs;

            return View();
        }

        // GET: Home/About
        public IActionResult About()
        {
            return View();
        }

        // GET: Home/Contact
        public IActionResult Contact()
        {
            return View();
        }

        // POST: Home/Contact - YANGILANDI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string message)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(message))
            {
                TempData["Error"] = "Barcha maydonlarni to'ldiring!";
                return View();
            }

            // Yangi xabarni saqlash
            var contactMessage = new ContactMessage
            {
                FullName = name,
                Email = email,
                Message = message,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabaringiz muvaffaqiyatli yuborildi! Tez orada siz bilan bog'lanamiz.";
            return RedirectToAction("Contact");
        }

        // GET: Home/Services
        public IActionResult Services()
        {
            return View();
        }

        // GET: Home/Error
        public IActionResult Error()
        {
            return View();
        }
    }
}