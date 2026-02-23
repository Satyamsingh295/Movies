using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;

namespace MovieApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalMovies = await _context.Movies.CountAsync();
            ViewBag.TotalTVShows = await _context.TVShows.CountAsync();
            ViewBag.TotalActors = await _context.Actors.CountAsync();

            ViewBag.RecentUsers = await _context.Users
                .OrderByDescending(u => u.MemberSince)
                .Take(5)
                .ToListAsync();

            ViewBag.PopularMovies = await _context.Movies
                .OrderByDescending(m => m.UserMovies.Count)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // GET: Admin/Movies
        public async Task<IActionResult> Movies()
        {
            var movies = await _context.Movies
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .ToListAsync();
            return View(movies);
        }

        // GET: Admin/CreateMovie
        public IActionResult CreateMovie()
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View();
        }

        // POST: Admin/CreateMovie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMovie(Movie movie, int[] selectedGenres)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();

                foreach (var genreId in selectedGenres)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = movie.Id,
                        GenreId = genreId
                    });
                }
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Movies));
            }
            ViewBag.Genres = _context.Genres.ToList();
            return View(movie);
        }

        // GET: Admin/EditMovie/5
        public async Task<IActionResult> EditMovie(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            ViewBag.Genres = _context.Genres.ToList();
            ViewBag.SelectedGenres = movie.MovieGenres.Select(mg => mg.GenreId).ToArray();

            return View(movie);
        }

        // POST: Admin/EditMovie/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMovie(int id, Movie movie, int[] selectedGenres)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(movie);

                // Update genres
                var existingGenres = _context.MovieGenres.Where(mg => mg.MovieId == id);
                _context.MovieGenres.RemoveRange(existingGenres);

                foreach (var genreId in selectedGenres)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = movie.Id,
                        GenreId = genreId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Movies));
            }
            return View(movie);
        }

        // POST: Admin/DeleteMovie/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Movies));
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }
    }
}