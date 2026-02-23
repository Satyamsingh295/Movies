using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Models.ViewModels;

namespace MovieApp.Controllers
{
    public class NewsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NewsController> _logger;

        public NewsController(AppDbContext context, ILogger<NewsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string category = "all", int page = 1)
        {
            int pageSize = 9;
            var query = _context.NewsArticles.OrderByDescending(n => n.PublishedDate).AsQueryable();

            if (category != "all")
                query = query.Where(n => n.Category == category);

            var totalItems = await query.CountAsync();
            var articles = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModel = new NewsIndexViewModel
            {
                FeaturedArticle = articles.FirstOrDefault(),
                Articles = articles.Skip(1).ToList(),
                Categories = await GetCategories(),
                CurrentCategory = category,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.NewsArticles
                .FirstOrDefaultAsync(n => n.Id == id);

            if (article == null) return NotFound();

            var relatedArticles = await _context.NewsArticles
                .Where(n => n.Category == article.Category && n.Id != id)
                .OrderByDescending(n => n.PublishedDate)
                .Take(3)
                .ToListAsync();

            var viewModel = new NewsDetailsViewModel
            {
                Article = article,
                RelatedArticles = relatedArticles
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                return Json(new { success = false, message = "Invalid email" });

            var exists = await _context.NewsletterSubscribers
                .AnyAsync(s => s.Email == email);

            if (!exists)
            {
                _context.NewsletterSubscribers.Add(new NewsletterSubscriber
                {
                    Email = email,
                    SubscribedDate = DateTime.UtcNow,
                    IsActive = true
                });
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Subscribed successfully!" });
        }

        private async Task<List<string>> GetCategories()
        {
            return await _context.NewsArticles
                .Select(n => n.Category)
                .Distinct()
                .ToListAsync();
        }
    }
}