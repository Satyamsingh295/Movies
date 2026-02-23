using System.Text.Json.Serialization;

namespace MovieApp.Models.ApiModels
{
    // ===== MOVIE MODEL =====
    public class ApiMovie
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("overview")]
        public string Overview { get; set; }

        [JsonPropertyName("poster_path")]
        public string PosterPath { get; set; }

        [JsonPropertyName("backdrop_path")]
        public string BackdropPath { get; set; }

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; }

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        [JsonPropertyName("vote_count")]
        public int VoteCount { get; set; }

        [JsonPropertyName("genre_ids")]
        public List<int> GenreIds { get; set; }

        public string FullPosterUrl => string.IsNullOrEmpty(PosterPath)
            ? "/images/no-poster.jpg"
            : $"https://image.tmdb.org/t/p/w500{PosterPath}";

        public string FullBackdropUrl => string.IsNullOrEmpty(BackdropPath)
            ? "/images/no-backdrop.jpg"
            : $"https://image.tmdb.org/t/p/original{BackdropPath}";
    }

    // ===== TV SHOW MODEL =====
    public class ApiTVShow
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("overview")]
        public string Overview { get; set; }

        [JsonPropertyName("poster_path")]
        public string PosterPath { get; set; }

        [JsonPropertyName("backdrop_path")]
        public string BackdropPath { get; set; }

        [JsonPropertyName("first_air_date")]
        public string FirstAirDate { get; set; }

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        [JsonPropertyName("vote_count")]
        public int VoteCount { get; set; }

        [JsonPropertyName("genre_ids")]
        public List<int> GenreIds { get; set; }

        public string FullPosterUrl => string.IsNullOrEmpty(PosterPath)
            ? "/images/no-poster.jpg"
            : $"https://image.tmdb.org/t/p/w500{PosterPath}";
    }

    // ===== MOVIE DETAILS MODEL =====
    public class ApiMovieDetails : ApiMovie
    {
        [JsonPropertyName("runtime")]
        public int? Runtime { get; set; }

        [JsonPropertyName("genres")]
        public List<ApiGenre> Genres { get; set; }

        [JsonPropertyName("credits")]
        public ApiCredits Credits { get; set; }

        [JsonPropertyName("videos")]
        public ApiVideos Videos { get; set; }
    }

    // ===== TV SHOW DETAILS MODEL =====
    public class ApiTVShowDetails : ApiTVShow
    {
        [JsonPropertyName("number_of_seasons")]
        public int NumberOfSeasons { get; set; }

        [JsonPropertyName("number_of_episodes")]
        public int NumberOfEpisodes { get; set; }

        [JsonPropertyName("genres")]
        public List<ApiGenre> Genres { get; set; }

        [JsonPropertyName("credits")]
        public ApiCredits Credits { get; set; }

        [JsonPropertyName("videos")]
        public ApiVideos Videos { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    // ===== GENRE MODEL =====
    public class ApiGenre
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    // ===== CREDITS MODEL =====
    public class ApiCredits
    {
        [JsonPropertyName("cast")]
        public List<ApiCast> Cast { get; set; }

        [JsonPropertyName("crew")]
        public List<ApiCrew> Crew { get; set; }
    }

    // ===== CAST MODEL =====
    public class ApiCast
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("character")]
        public string Character { get; set; }

        [JsonPropertyName("profile_path")]
        public string ProfilePath { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        public string FullProfileUrl => string.IsNullOrEmpty(ProfilePath)
            ? "/images/no-actor.jpg"
            : $"https://image.tmdb.org/t/p/w185{ProfilePath}";
    }

    // ===== CREW MODEL =====
    public class ApiCrew
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("job")]
        public string Job { get; set; }

        [JsonPropertyName("department")]
        public string Department { get; set; }

        [JsonPropertyName("profile_path")]
        public string ProfilePath { get; set; }
    }

    // ===== VIDEOS MODEL =====
    public class ApiVideos
    {
        [JsonPropertyName("results")]
        public List<ApiVideo> Results { get; set; }
    }

    // ===== VIDEO MODEL =====
    public class ApiVideo
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("site")]
        public string Site { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        public string YouTubeUrl => $"https://www.youtube.com/watch?v={Key}";
    }

    // ===== PERSON/ACTOR MODEL =====
    public class ApiPerson
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("profile_path")]
        public string ProfilePath { get; set; }

        [JsonPropertyName("known_for_department")]
        public string KnownForDepartment { get; set; }

        [JsonPropertyName("known_for")]
        public List<ApiMovie> KnownFor { get; set; }

        public string FullProfileUrl => string.IsNullOrEmpty(ProfilePath)
            ? "/images/no-actor.jpg"
            : $"https://image.tmdb.org/t/p/w185{ProfilePath}";
    }

    // ===== PERSON DETAILS MODEL =====
    public class ApiPersonDetails : ApiPerson
    {
        [JsonPropertyName("biography")]
        public string Biography { get; set; }

        [JsonPropertyName("birthday")]
        public string Birthday { get; set; }

        [JsonPropertyName("deathday")]
        public string Deathday { get; set; }

        [JsonPropertyName("place_of_birth")]
        public string PlaceOfBirth { get; set; }

        [JsonPropertyName("also_known_as")]
        public List<string> AlsoKnownAs { get; set; }
    }
}