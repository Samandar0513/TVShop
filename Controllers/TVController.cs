using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TVShop.Data;
using TVShop.Models;

namespace TVShop.Controllers
{
    public class TVController : Controller
    {
        private readonly AppDbContext _context;

        public TVController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TV/Index - Barcha televizorlar
        public async Task<IActionResult> Index(string search, string brand, string sortBy, int? minPrice, int? maxPrice)
        {
            
            var query = _context.Televisions
                .Where(t => t.IsAvailable && t.StockQuantity > 0)
                .AsQueryable();

            // Qidiruv
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(t =>
                    t.Brand.ToLower().Contains(search) ||
                    t.ModelName.ToLower().Contains(search) ||
                    t.Description.ToLower().Contains(search));
            }

            // Brand bo'yicha filter
            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(t => t.Brand == brand);
            }

            // Narx oralig'i
            if (minPrice.HasValue)
            {
                query = query.Where(t => t.Price >= minPrice);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }

            // Saralash
            query = sortBy switch
            {
                "price_asc" => query.OrderBy(t => t.Price),
                "price_desc" => query.OrderByDescending(t => t.Price),
                "name_asc" => query.OrderBy(t => t.ModelName),
                "name_desc" => query.OrderByDescending(t => t.ModelName),
                "newest" => query.OrderByDescending(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.IsFeatured).ThenByDescending(t => t.CreatedAt)
            };

            var televisions = await query.ToListAsync();

            // Barcha brandlar (filter uchun)
            ViewBag.Brands = await _context.Televisions
                .Where(t => t.IsAvailable)
                .Select(t => t.Brand)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Brand = brand;
            ViewBag.SortBy = sortBy;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(televisions);
        }
        //.Where(t => (t.DiscountPrice ?? t.Price) > 14000000)
        //.Where(t => t.SmartTV != null && t.SmartTV.Contains("Google"))
        //.Where(t => t.ScreenSize > 50)

        // GET: TV/Details/5 - Televizor tafsilotlari
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var television = await _context.Televisions
                .FirstOrDefaultAsync(t => t.Id == id);

            if (television == null)
            {
                return NotFound();
            }

            // O'xshash televizorlar (bir xil brand yoki o'lcham)
            var similarTVs = await _context.Televisions
                .Where(t =>
                    t.Id != id &&
                    t.IsAvailable &&
                    t.StockQuantity > 0 &&
                    (t.Brand == television.Brand || t.ScreenSize == television.ScreenSize))
                .Take(4)
                .ToListAsync();

            ViewBag.SimilarTVs = similarTVs;

            return View(television);
        }

        // GET: TV/Search - AJAX qidiruv
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new List<object>());
            }

            term = term.ToLower();
            var results = await _context.Televisions
                .Where(t =>
                    t.IsAvailable &&
                    t.StockQuantity > 0 &&
                    (t.Brand.ToLower().Contains(term) ||
                     t.ModelName.ToLower().Contains(term)))
                .Take(10)
                .Select(t => new
                {
                    id = t.Id,
                    brand = t.Brand,
                    model = t.ModelName,
                    price = t.DiscountPrice ?? t.Price,
                    image = t.ImageUrl
                })
                .ToListAsync();

            return Json(results);
        }

        // GET: TV/Brands - Barcha brandlar
        public async Task<IActionResult> Brands()
        {
            var brands = await _context.Televisions
                .Where(t => t.IsAvailable && t.StockQuantity > 0)
                .GroupBy(t => t.Brand)
                .Select(g => new
                {
                    Brand = g.Key,
                    Count = g.Count(),
                    MinPrice = g.Min(t => t.DiscountPrice ?? t.Price),
                    MaxPrice = g.Max(t => t.DiscountPrice ?? t.Price)
                })
                .OrderBy(b => b.Brand)
                .ToListAsync();

            return View(brands);
        }

        // GET: TV/Featured - Featured televizorlar
        public async Task<IActionResult> Featured()
        {
            var featuredTVs = await _context.Televisions
                .Where(t => t.IsFeatured && t.IsAvailable && t.StockQuantity > 0)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(featuredTVs);
        }

        // GET: TV/Discount - Chegirmali televizorlar
        public async Task<IActionResult> Discount()
        {
            var discountTVs = await _context.Televisions
                .Where(t => t.IsAvailable && t.StockQuantity > 0 && t.DiscountPrice != null)
                .OrderByDescending(t => (t.Price - t.DiscountPrice) / t.Price) // Eng katta chegirma
                .ToListAsync();

            return View(discountTVs);
        }
    }
}