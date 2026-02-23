using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Models.ViewModels;
using System.Security.Claims;

namespace MovieApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(AppDbContext context, ILogger<MoviesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Movie
        [HttpGet]
        public async Task<IActionResult> Index(string searchString, int? genreId, string sortBy = "popularity")
        {
            var query = _context.Movies
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(m => m.Title.Contains(searchString));

            if (genreId.HasValue)
                query = query.Where(m => m.MovieGenres.Any(mg => mg.GenreId == genreId));

            query = sortBy switch
            {
                "title" => query.OrderBy(m => m.Title),
                "releaseDate" => query.OrderByDescending(m => m.ReleaseDate),
                "rating" => query.OrderByDescending(m => m.VoteAverage),
                _ => query.OrderByDescending(m => m.VoteAverage)
            };

            var viewModel = new MovieIndexViewModel
            {
                Movies = await query.ToListAsync(),
                Genres = await _context.Genres.ToListAsync(),
                SearchString = searchString,
                SelectedGenreId = genreId,
                SortBy = sortBy
            };

            return View(viewModel);
        }

        // GET: Movie/Details/5
        [HttpGet("details/{id}")]  // ← ADD THIS ROUTE ATTRIBUTE
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            UserMovie userMovie = null;

            if (userId != null)
            {
                userMovie = await _context.UserMovies
                    .FirstOrDefaultAsync(um => um.UserId == userId && um.MovieId == id);
            }

            var similarMovies = await GetSimilarMovies(movie);

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                UserMovie = userMovie,
                SimilarMovies = similarMovies,
                Cast = movie.MovieActors?.Take(10).ToList() ?? new List<MovieActor>()
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ToggleWatchlist(int movieId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userMovie = await _context.UserMovies
                .FirstOrDefaultAsync(um => um.UserId == userId && um.MovieId == movieId);

            if (userMovie == null)
            {
                userMovie = new UserMovie
                {
                    UserId = userId,
                    MovieId = movieId,
                    IsWatched = true,
                    WatchedDate = DateTime.UtcNow
                };
                _context.UserMovies.Add(userMovie);
            }
            else
            {
                userMovie.IsWatched = !userMovie.IsWatched;
                if (userMovie.IsWatched) userMovie.WatchedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isWatched = userMovie.IsWatched });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int movieId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userMovie = await _context.UserMovies
                .FirstOrDefaultAsync(um => um.UserId == userId && um.MovieId == movieId);

            if (userMovie == null)
            {
                userMovie = new UserMovie
                {
                    UserId = userId,
                    MovieId = movieId,
                    IsFavorite = true
                };
                _context.UserMovies.Add(userMovie);
            }
            else
            {
                userMovie.IsFavorite = !userMovie.IsFavorite;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isFavorite = userMovie.IsFavorite });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Rate(int movieId, int rating)
        {
            if (rating < 1 || rating > 10) return BadRequest();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userMovie = await _context.UserMovies
                .FirstOrDefaultAsync(um => um.UserId == userId && um.MovieId == movieId);

            if (userMovie == null)
            {
                userMovie = new UserMovie
                {
                    UserId = userId,
                    MovieId = movieId,
                    UserRating = rating,
                    IsWatched = true,
                    WatchedDate = DateTime.UtcNow
                };
                _context.UserMovies.Add(userMovie);
            }
            else
            {
                userMovie.UserRating = rating;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, rating });
        }

        private async Task<List<Movie>> GetSimilarMovies(Movie movie)
        {
            if (movie.MovieGenres == null || !movie.MovieGenres.Any())
                return new List<Movie>();

            var genreIds = movie.MovieGenres.Select(mg => mg.GenreId).ToList();

            return await _context.Movies
                .Include(m => m.MovieGenres)
                .Where(m => m.Id != movie.Id && m.MovieGenres.Any(mg => genreIds.Contains(mg.GenreId)))
                .OrderByDescending(m => m.VoteAverage)
                .Take(5)
                .ToListAsync();
        }
    }
}