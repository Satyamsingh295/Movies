using MovieApp.Models.ApiModels;
using System.Text.Json;

namespace MovieApp.Services
{
    public class MovieApi : IMovieApi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public MovieApi(IConfiguration configuration)
        {
            _apiKey = configuration["TMDB:ApiKey"];
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://api.themoviedb.org/3");
        }

        public async Task<List<ApiMovie>> GetTrendingMoviesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/trending/movie/day?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                var movies = new List<ApiMovie>();

                foreach (var item in results.EnumerateArray())
                {
                    movies.Add(new ApiMovie
                    {
                        Id = item.GetProperty("id").GetInt32(),
                        Title = item.GetProperty("title").GetString(),
                        Overview = item.GetProperty("overview").GetString(),
                        PosterPath = item.TryGetProperty("poster_path", out var poster) ? poster.GetString() : null,
                        ReleaseDate = item.TryGetProperty("release_date", out var date) ? date.GetString() : null,
                        VoteAverage = item.GetProperty("vote_average").GetDouble()
                    });
                }

                return movies;
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiTVShow>> GetTrendingTVShowsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/trending/tv/day?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                var shows = new List<ApiTVShow>();

                foreach (var item in results.EnumerateArray())
                {
                    shows.Add(new ApiTVShow
                    {
                        Id = item.GetProperty("id").GetInt32(),
                        Name = item.GetProperty("name").GetString(),
                        Overview = item.GetProperty("overview").GetString(),
                        PosterPath = item.TryGetProperty("poster_path", out var poster) ? poster.GetString() : null,
                        FirstAirDate = item.TryGetProperty("first_air_date", out var date) ? date.GetString() : null,
                        VoteAverage = item.GetProperty("vote_average").GetDouble()
                    });
                }

                return shows;
            }
            catch
            {
                return new List<ApiTVShow>();
            }
        }

        public async Task<ApiMovieDetails> GetMovieDetailsAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/{id}?api_key={_apiKey}&append_to_response=credits");
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ApiMovieDetails>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<ApiMovie>> SearchMoviesAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(query)}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiMovie>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiMovie>();
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiPerson>> GetPopularPeopleAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/person/popular?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiPerson>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiPerson>();
            }
            catch
            {
                return new List<ApiPerson>();
            }
        }

        public async Task<List<ApiMovie>> GetPopularMoviesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/popular?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiMovie>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiMovie>();
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiMovie>> GetNowPlayingMoviesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/now_playing?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiMovie>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiMovie>();
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiMovie>> GetUpcomingMoviesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/upcoming?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiMovie>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiMovie>();
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiMovie>> GetTopRatedMoviesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/top_rated?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiMovie>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiMovie>();
            }
            catch
            {
                return new List<ApiMovie>();
            }
        }

        public async Task<List<ApiTVShow>> GetPopularTVShowsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"/tv/popular?api_key={_apiKey}");
                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var results = root.GetProperty("results");

                return JsonSerializer.Deserialize<List<ApiTVShow>>(results.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                       ?? new List<ApiTVShow>();
            }
            catch
            {
                return new List<ApiTVShow>();
            }
        }

        public async Task<ApiTVShowDetails> GetTVShowDetailsAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/tv/{id}?api_key={_apiKey}&append_to_response=credits");
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ApiTVShowDetails>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return null;
            }
        }

        public async Task<ApiPersonDetails> GetPersonDetailsAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/person/{id}?api_key={_apiKey}&append_to_response=movie_credits");
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ApiPersonDetails>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return null;
            }
        }
    }
}