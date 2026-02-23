using MovieApp.Models.Entities;

namespace MovieApp.Models.ViewModels
{
    public class TVShowIndexViewModel
    {
        public List<TVShow> TVShows { get; set; }
        public List<Genre> Genres { get; set; }
        public string SearchString { get; set; }
        public int? SelectedGenreId { get; set; }
        public string SortBy { get; set; }
    }

    public class TVShowDetailsViewModel
    {
        public TVShow TVShow { get; set; }
        public UserTVShow UserTVShow { get; set; }
        public List<SeasonViewModel> Seasons { get; set; }
        public List<EpisodeViewModel> LatestEpisodes { get; set; }
        public List<TVShowActor> Cast { get; set; }
    }

    public class SeasonViewModel
    {
        public int SeasonNumber { get; set; }
        public int EpisodeCount { get; set; }
        public string PosterPath { get; set; }
        public DateTime? AirDate { get; set; }
        public string Overview { get; set; }
    }

    public class EpisodeViewModel
    {
        public int TVShowId { get; set; }
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }
        public string StillPath { get; set; }
        public DateTime? AirDate { get; set; }
        public double? VoteAverage { get; set; }
        public int? Runtime { get; set; }
    }

    public class SeasonDetailsViewModel
    {
        public int TVShowId { get; set; }
        public string TVShowTitle { get; set; }
        public int SeasonNumber { get; set; }
        public List<EpisodeViewModel> Episodes { get; set; }
    }
}