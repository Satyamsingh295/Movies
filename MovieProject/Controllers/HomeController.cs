using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Models.ViewModels;
using MovieApp.Services;

namespace MovieApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMovieApi _movieApi;

        public HomeController(AppDbContext context, IMovieApi movieApi)
        {
            _context = context;
            _movieApi = movieApi;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var viewModel = new HomeViewModel
                {
                    TrendingMovies = await _context.Movies.ToListAsync() ?? new List<Movie>(),
                    TrendingTVShows = await _context.TVShows.ToListAsync() ?? new List<TVShow>(),
                    PopularActors = await _context.Actors.ToListAsync() ?? new List<Actor>(),
                    RecentMovies = await _context.Movies.OrderByDescending(m => m.ReleaseDate).Take(6).ToListAsync() ?? new List<Movie>()
                };
                return View("HomePage", viewModel);
            }
            else
            {
                var apiMovies = await _movieApi.GetTrendingMoviesAsync();

                var viewModel = new HomeViewModel
                {
                    TrendingMovies = apiMovies?.Select(m => new Movie
                    {
                        Title = m.Title,
                        PosterPath = string.IsNullOrEmpty(m.PosterPath) ? "/images/no-poster.jpg" : $"https://image.tmdb.org/t/p/w500{m.PosterPath}",
                        VoteAverage = m.VoteAverage,
                        Overview = m.Overview
                    }).ToList() ?? new List<Movie>(),
                    TrendingTVShows = new List<TVShow>(),
                    PopularActors = new List<Actor>(),
                    RecentMovies = new List<Movie>()
                };

                return View("Landing", viewModel);
            }
        }
    }
}