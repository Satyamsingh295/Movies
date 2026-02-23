using MovieApp.Models.Entities;

namespace MovieApp.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Movie> TrendingMovies { get; set; }
        public List<TVShow> TrendingTVShows { get; set; }
        public List<Actor> PopularActors { get; set; }
        public List<Movie> RecentMovies { get; set; }
    }
}