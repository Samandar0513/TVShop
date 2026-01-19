using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TVShop.Data;
using TVShop.Helpers;
using TVShop.Models;

namespace TVShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User model, string confirmPassword)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            // Validatsiya
            if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
            {
                TempData["Error"] = "Ism va familiyani kiriting!";
                return View(model);
            }

            if (!ValidationHelper.IsValidEmail(model.Email))
            {
                TempData["Error"] = "Email formatini to'g'ri kiriting!";
                return View(model);
            }

            if (!ValidationHelper.IsValidPhoneNumber(model.PhoneNumber))
            {
                TempData["Error"] = "Telefon raqamini to'g'ri kiriting! (+998XXXXXXXXX)";
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.PasswordHash) || model.PasswordHash != confirmPassword)
            {
                TempData["Error"] = "Parollar mos kelmadi!";
                return View(model);
            }

            if (!ValidationHelper.IsStrongPassword(model.PasswordHash))
            {
                TempData["Error"] = "Parol kamida 8 ta belgidan iborat bo'lishi va katta-kichik harflar hamda raqamlardan tashkil topishi kerak!";
                return View(model);
            }

            // Email allaqachon mavjudmi?
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                TempData["Error"] = "Bu email allaqachon ro'yxatdan o'tgan!";
                return View(model);
            }

            // Parolni hash qilish
            model.PasswordHash = PasswordHelper.HashPassword(model.PasswordHash);
            model.Role = "User";
            model.CreatedAt = DateTime.Now;
            model.IsActive = true;

            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            // Cart yaratish
            var cart = new Cart
            {
                UserId = model.Id,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ro'yxatdan muvaffaqiyatli o'tdingiz! Iltimos, tizimga kiring.";
            return RedirectToAction("Login");
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Email va parolni kiriting!";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                TempData["Error"] = "Email yoki parol noto'g'ri!";
                return View();
            }

            if (!user.IsActive)
            {
                TempData["Error"] = "Sizning hisobingiz bloklangan!";
                return View();
            }

            // Authentication Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Role asosida yo'naltirish
            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Logout
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Session ni tozalash
            HttpContext.Session.Clear();

            // Authentication cookie ni o'chirish
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["Success"] = "Tizimdan muvaffaqiyatli chiqdingiz!";
            return RedirectToAction("Index", "Home");
        }

        // Yoki POST metod sifatida
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogoutPost()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["Success"] = "Tizimdan muvaffaqiyatli chiqdingiz!";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(User model)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;

            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Profil muvaffaqiyatli yangilandi!";
            return RedirectToAction("Profile");
        }

        // GET: Account/ChangePassword
        public IActionResult ChangePassword()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login");

            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["Error"] = "Barcha maydonlarni to'ldiring!";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Yangi parollar mos kelmadi!";
                return View();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.FindAsync(userId);

            if (user == null || !PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash))
            {
                TempData["Error"] = "Joriy parol noto'g'ri!";
                return View();
            }

            if (!ValidationHelper.IsStrongPassword(newPassword))
            {
                TempData["Error"] = "Yangi parol kamida 8 ta belgidan iborat bo'lishi va katta-kichik harflar hamda raqamlardan tashkil topishi kerak!";
                return View();
            }

            user.PasswordHash = PasswordHelper.HashPassword(newPassword);
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Parol muvaffaqiyatli o'zgartirildi!";
            return RedirectToAction("Profile");
        }

        // GET: Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}