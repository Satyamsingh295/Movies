using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models;
using MovieApp.Models.Entities;
using System.Security.Claims;

namespace MovieApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Profile
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            // Get user statistics
            var watchedMovies = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && um.IsWatched)
                .ToListAsync();

            var favoriteMovies = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && um.IsFavorite)
                .ToListAsync();

            var watchlist = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && !um.IsWatched)
                .ToListAsync();

            var recentActivities = await GetRecentActivities(userId);

            ViewBag.WatchedCount = watchedMovies.Count;
            ViewBag.FavoriteCount = favoriteMovies.Count;
            ViewBag.WatchlistCount = watchlist.Count;
            ViewBag.WatchedMovies = watchedMovies;
            ViewBag.FavoriteMovies = favoriteMovies;
            ViewBag.Watchlist = watchlist;
            ViewBag.RecentActivities = recentActivities;

            return View(user);
        }

        // GET: Profile/Watchlist
        public async Task<IActionResult> Watchlist()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var watchlist = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && !um.IsWatched)
                .OrderByDescending(um => um.Id)
                .ToListAsync();

            return View(watchlist);
        }

        // GET: Profile/Favorites
        public async Task<IActionResult> Favorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favorites = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && um.IsFavorite)
                .OrderByDescending(um => um.Id)
                .ToListAsync();

            return View(favorites);
        }

        // GET: Profile/Watched
        public async Task<IActionResult> Watched()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var watched = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && um.IsWatched)
                .OrderByDescending(um => um.WatchedDate)
                .ToListAsync();

            return View(watched);
        }

        // POST: Profile/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ApplicationUser model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error updating profile";
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method for recent activities
        private async Task<List<object>> GetRecentActivities(string userId)
        {
            var activities = new List<object>();

            var recentWatched = await _context.UserMovies
                .Include(um => um.Movie)
                .Where(um => um.UserId == userId && um.WatchedDate != null)
                .OrderByDescending(um => um.WatchedDate)
                .Take(5)
                .Select(um => new
                {
                    Type = "watched",
                    Title = um.Movie.Title,
                    Date = um.WatchedDate,
                    Poster = um.Movie.PosterPath
                })
                .ToListAsync();

            activities.AddRange(recentWatched);

            return activities.OrderByDescending(a => ((dynamic)a).Date).Take(5).ToList<object>();
        }
    }
}