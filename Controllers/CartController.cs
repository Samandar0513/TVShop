using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TVShop.Data;
using TVShop.Models;

namespace TVShop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cart/Index - Savat ko'rish
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Television)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                // Agar cart mavjud bo'lmasa, yangi yaratish
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return View(cart);
        }

        // POST: Cart/AddToCart - Savatga qo'shish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int televisionId, int quantity = 1)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // TV mavjudligini tekshirish
            var television = await _context.Televisions.FindAsync(televisionId);
            if (television == null || !television.IsAvailable || television.StockQuantity < quantity)
            {
                TempData["Error"] = "Bu mahsulot mavjud emas yoki yetarli miqdorda yo'q!";
                return RedirectToAction("Details", "TV", new { id = televisionId });
            }

            // User cartini olish yoki yaratish
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // Savatchada allaqachon bor-yo'qligini tekshirish
            var existingItem = cart.CartItems?.FirstOrDefault(ci => ci.TelevisionId == televisionId);

            if (existingItem != null)
            {
                // Miqdorni tekshirish
                if (existingItem.Quantity + quantity > television.StockQuantity)
                {
                    TempData["Error"] = "Kechirasiz, bu mahsulotdan faqat " + television.StockQuantity + " dona mavjud!";
                    return RedirectToAction("Details", "TV", new { id = televisionId });
                }

                existingItem.Quantity += quantity;
                existingItem.UnitPrice = television.DiscountPrice ?? television.Price;
                _context.Update(existingItem);
            }
            else
            {
                // Yangi element qo'shish
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    TelevisionId = televisionId,
                    Quantity = quantity,
                    UnitPrice = television.DiscountPrice ?? television.Price,
                    AddedAt = DateTime.Now
                };
                _context.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Mahsulot savatga qo'shildi!";
            return RedirectToAction("Index");
        }

        // POST: Cart/UpdateQuantity - Miqdorni yangilash
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Television)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Element topilmadi!" });
            }

            // Miqdorni tekshirish
            if (quantity < 1)
            {
                return Json(new { success = false, message = "Miqdor kamida 1 bo'lishi kerak!" });
            }

            if (quantity > cartItem.Television.StockQuantity)
            {
                return Json(new { success = false, message = "Omborda yetarli miqdor yo'q!" });
            }

            cartItem.Quantity = quantity;
            cartItem.Cart.UpdatedAt = DateTime.Now;

            _context.Update(cartItem);
            await _context.SaveChangesAsync();

            // Yangilangan ma'lumotlarni qaytarish
            var subTotal = cartItem.SubTotal;
            var cartTotal = await _context.CartItems
                .Where(ci => ci.CartId == cartItem.CartId)
                .SumAsync(ci => ci.UnitPrice * ci.Quantity);

            return Json(new
            {
                success = true,
                subTotal = subTotal,
                cartTotal = cartTotal,
                message = "Miqdor yangilandi!"
            });
        }

        // POST: Cart/RemoveItem - Savatdan o'chirish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

            if (cartItem == null)
            {
                TempData["Error"] = "Element topilmadi!";
                return RedirectToAction("Index");
            }

            _context.CartItems.Remove(cartItem);

            var cart = await _context.Carts.FindAsync(cartItem.CartId);
            if (cart != null)
            {
                cart.UpdatedAt = DateTime.Now;
                _context.Update(cart);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Mahsulot savatdan o'chirildi!";
            return RedirectToAction("Index");
        }

        // POST: Cart/ClearCart - Savatni tozalash
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCart()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null && cart.CartItems.Any())
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                cart.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                TempData["Success"] = "Savat tozalandi!";
            }

            return RedirectToAction("Index");
        }

        // GET: Cart/GetCartCount - Savat elementlari soni (AJAX)
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var count = await _context.CartItems
                .Where(ci => ci.Cart.UserId == userId)
                .SumAsync(ci => ci.Quantity);

            return Json(new { count = count });
        }

        // GET: Cart/Checkout - Checkout sahifasiga o'tish
        public async Task<IActionResult> Checkout()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Television)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Savatingiz bo'sh!";
                return RedirectToAction("Index");
            }

            // Stock tekshirish
            foreach (var item in cart.CartItems)
            {
                if (item.Television.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"{item.Television.Brand} {item.Television.ModelName} uchun yetarli miqdor yo'q!";
                    return RedirectToAction("Index");
                }
            }

            var user = await _context.Users.FindAsync(userId);
            ViewBag.User = user;

            return View(cart);
        }
    }
}