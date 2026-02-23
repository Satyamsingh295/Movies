using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Models.ViewModels;

namespace MovieApp.Controllers
{
    public class StoreController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StoreController> _logger;

        public StoreController(AppDbContext context, ILogger<StoreController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string category = "all", string sortBy = "featured", int page = 1)
        {
            int pageSize = 12;
            var query = _context.Products.AsQueryable();

            if (category != "all")
                query = query.Where(p => p.Category == category);

            query = sortBy switch
            {
                "priceLow" => query.OrderBy(p => p.Price),
                "priceHigh" => query.OrderByDescending(p => p.Price),
                "rating" => query.OrderByDescending(p => p.Rating),
                "newest" => query.OrderByDescending(p => p.CreatedDate),
                _ => query.OrderByDescending(p => p.IsFeatured).ThenBy(p => p.Name)
            };

            var totalItems = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var featuredProduct = products.FirstOrDefault(p => p.IsFeatured);

            var viewModel = new StoreIndexViewModel
            {
                Products = products,
                FeaturedProduct = featuredProduct,
                Categories = await GetCategories(),
                CurrentCategory = category,
                CurrentSort = sortBy,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            var relatedProducts = await _context.Products
                .Where(p => p.Category == product.Category && p.Id != id)
                .OrderByDescending(p => p.Rating)
                .Take(4)
                .ToListAsync();

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                RelatedProducts = relatedProducts
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var cartId = HttpContext.Session.GetString("CartId") ?? Guid.NewGuid().ToString();
            HttpContext.Session.SetString("CartId", cartId);

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.ProductId == productId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    CartId = cartId,
                    ProductId = productId,
                    Quantity = quantity,
                    AddedDate = DateTime.UtcNow
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Added to cart!" });
        }

        private async Task<List<string>> GetCategories()
        {
            return await _context.Products
                .Select(p => p.Category)
                .Distinct()
                .ToListAsync();
        }
    }
}