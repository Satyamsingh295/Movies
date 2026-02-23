using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Models.ViewModels;
using System.Security.Claims;

namespace MovieApp.Controllers
{
    public class TVShowsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TVShowsController> _logger;

        public TVShowsController(AppDbContext context, ILogger<TVShowsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string searchString, int? genreId, string sortBy = "popularity")
        {
            var query = _context.TVShows
                .Include(t => t.TVShowGenres)
                .ThenInclude(tg => tg.Genre)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(t => t.Title.Contains(searchString));

            if (genreId.HasValue)
                query = query.Where(t => t.TVShowGenres.Any(tg => tg.GenreId == genreId));

            query = sortBy switch
            {
                "title" => query.OrderBy(t => t.Title),
                "firstAirDate" => query.OrderByDescending(t => t.FirstAirDate),
                "rating" => query.OrderByDescending(t => t.VoteAverage),
                _ => query.OrderByDescending(t => t.VoteAverage)
            };

            var viewModel = new TVShowIndexViewModel
            {
                TVShows = await query.ToListAsync(),
                Genres = await _context.Genres.ToListAsync(),
                SearchString = searchString,
                SelectedGenreId = genreId,
                SortBy = sortBy
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var tvShow = await _context.TVShows
                .Include(t => t.TVShowGenres).ThenInclude(tg => tg.Genre)
                .Include(t => t.TVShowActors).ThenInclude(ta => ta.Actor)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tvShow == null) return NotFound();

            var seasons = new List<SeasonViewModel>();
            if (tvShow.NumberOfSeasons.HasValue)
            {
                for (int i = 1; i <= tvShow.NumberOfSeasons.Value; i++)
                {
                    seasons.Add(new SeasonViewModel
                    {
                        SeasonNumber = i,
                        EpisodeCount = 10,
                        PosterPath = tvShow.PosterPath,
                        AirDate = tvShow.FirstAirDate?.AddMonths((i - 1) * 12),
                        Overview = $"Season {i} of {tvShow.Title}"
                    });
                }
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            UserTVShow userTVShow = null;

            if (userId != null)
            {
                userTVShow = await _context.UserTVShows
                    .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TVShowId == id);
            }

            var viewModel = new TVShowDetailsViewModel
            {
                TVShow = tvShow,
                UserTVShow = userTVShow,
                Seasons = seasons,
                LatestEpisodes = GetLatestEpisodes(tvShow.Id, tvShow.NumberOfSeasons ?? 1),
                Cast = tvShow.TVShowActors?.Take(10).ToList() ?? new List<TVShowActor>()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Season(int id, int seasonNumber)
        {
            var tvShow = await _context.TVShows.FirstOrDefaultAsync(t => t.Id == id);
            if (tvShow == null) return NotFound();

            var episodes = new List<EpisodeViewModel>();
            for (int i = 1; i <= 10; i++)
            {
                episodes.Add(new EpisodeViewModel
                {
                    TVShowId = tvShow.Id,
                    SeasonNumber = seasonNumber,
                    EpisodeNumber = i,
                    Title = $"Episode {i}",
                    Overview = $"Episode {i} of season {seasonNumber}",
                    StillPath = tvShow.PosterPath,
                    AirDate = DateTime.Now.AddDays(-(10 - i) * 7),
                    VoteAverage = 7.5 + (i * 0.1),
                    Runtime = 45 + (i % 10)
                });
            }

            var viewModel = new SeasonDetailsViewModel
            {
                TVShowId = tvShow.Id,
                TVShowTitle = tvShow.Title,
                SeasonNumber = seasonNumber,
                Episodes = episodes
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ToggleWatchlist(int tvShowId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userTVShow = await _context.UserTVShows
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TVShowId == tvShowId);

            if (userTVShow == null)
            {
                userTVShow = new UserTVShow
                {
                    UserId = userId,
                    TVShowId = tvShowId,
                    IsWatched = true,
                    WatchedDate = DateTime.UtcNow
                };
                _context.UserTVShows.Add(userTVShow);
            }
            else
            {
                userTVShow.IsWatched = !userTVShow.IsWatched;
                if (userTVShow.IsWatched) userTVShow.WatchedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isWatched = userTVShow.IsWatched });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int tvShowId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userTVShow = await _context.UserTVShows
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TVShowId == tvShowId);

            if (userTVShow == null)
            {
                userTVShow = new UserTVShow
                {
                    UserId = userId,
                    TVShowId = tvShowId,
                    IsFavorite = true
                };
                _context.UserTVShows.Add(userTVShow);
            }
            else
            {
                userTVShow.IsFavorite = !userTVShow.IsFavorite;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, isFavorite = userTVShow.IsFavorite });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProgress(int tvShowId, int season, int episode)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userTVShow = await _context.UserTVShows
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TVShowId == tvShowId);

            if (userTVShow == null)
            {
                userTVShow = new UserTVShow
                {
                    UserId = userId,
                    TVShowId = tvShowId,
                    CurrentSeason = season,
                    CurrentEpisode = episode,
                    IsWatched = true,
                    LastWatched = DateTime.UtcNow
                };
                _context.UserTVShows.Add(userTVShow);
            }
            else
            {
                userTVShow.CurrentSeason = season;
                userTVShow.CurrentEpisode = episode;
                userTVShow.LastWatched = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, season, episode });
        }

        private List<EpisodeViewModel> GetLatestEpisodes(int tvShowId, int totalSeasons)
        {
            var episodes = new List<EpisodeViewModel>();
            int startSeason = Math.Max(1, totalSeasons - 1);

            for (int s = totalSeasons; s >= startSeason; s--)
                for (int e = 10; e >= 8; e--)
                    episodes.Add(new EpisodeViewModel
                    {
                        TVShowId = tvShowId,
                        SeasonNumber = s,
                        EpisodeNumber = e,
                        Title = $"Episode {e}",
                        Overview = $"Episode {e} of season {s}",
                        StillPath = null,
                        AirDate = DateTime.Now.AddDays(-(totalSeasons - s) * 30 - (10 - e) * 7),
                        VoteAverage = Math.Round(8.0 + (s * 0.1) - (e * 0.05), 1),
                        Runtime = 45 + (e % 10)
                    });

            return episodes.Take(6).ToList();
        }
    }
}