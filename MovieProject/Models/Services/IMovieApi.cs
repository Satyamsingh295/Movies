using MovieApp.Models.ApiModels;

namespace MovieApp.Services
{
    public interface IMovieApi
    {
        Task<List<ApiMovie>> GetTrendingMoviesAsync();
        Task<List<ApiMovie>> GetPopularMoviesAsync();
        Task<List<ApiMovie>> GetNowPlayingMoviesAsync();
        Task<List<ApiMovie>> GetUpcomingMoviesAsync();
        Task<List<ApiMovie>> GetTopRatedMoviesAsync();
        Task<ApiMovieDetails> GetMovieDetailsAsync(int id);
        Task<List<ApiMovie>> SearchMoviesAsync(string query);
        Task<List<ApiTVShow>> GetTrendingTVShowsAsync();
        Task<List<ApiTVShow>> GetPopularTVShowsAsync();
        Task<ApiTVShowDetails> GetTVShowDetailsAsync(int id);
        Task<List<ApiPerson>> GetPopularPeopleAsync();
        Task<ApiPersonDetails> GetPersonDetailsAsync(int id);
    }
}