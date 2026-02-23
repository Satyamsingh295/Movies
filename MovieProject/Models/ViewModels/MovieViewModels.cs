using MovieApp.Models.Entities;

namespace MovieApp.Models.ViewModels
{
    public class MovieIndexViewModel
    {
        public List<Movie> Movies { get; set; }
        public List<Genre> Genres { get; set; }
        public int? SelectedGenreId { get; set; }
        public string SearchString { get; set; }
        public string SortBy { get; set; }
    }

    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; }
        public List<Movie> SimilarMovies { get; set; }
        public List<MovieActor> Cast { get; set; }
        public UserMovie UserMovie { get; set; }
    }
}