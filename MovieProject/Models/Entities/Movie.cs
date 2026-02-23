using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models.Entities
{
    // ===== MOVIE CLASS =====
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Overview { get; set; }

        // Added Tagline property used by views
        public string? Tagline { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        public string? PosterPath { get; set; }

        public string? BackdropPath { get; set; }

        public double? VoteAverage { get; set; }

        public int? VoteCount { get; set; }

        public int? Runtime { get; set; }

        public string? TrailerUrl { get; set; }

        public int? TMDBId { get; set; }

        // Navigation properties
        public ICollection<MovieGenre> MovieGenres { get; set; }
        public ICollection<MovieActor> MovieActors { get; set; }
        public ICollection<UserMovie> UserMovies { get; set; }
    }

    // ===== MOVIE GENRE JUNCTION =====
    public class MovieGenre
    {
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }

    // ===== MOVIE ACTOR JUNCTION =====
    public class MovieActor
    {
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public int ActorId { get; set; }
        public Actor Actor { get; set; }
        public string? Character { get; set; }
    }

    // ===== TV SHOW CLASS =====
    public class TVShow
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Overview { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FirstAirDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? LastAirDate { get; set; }

        public string? PosterPath { get; set; }

        public string? BackdropPath { get; set; }

        public double? VoteAverage { get; set; }

        public int? VoteCount { get; set; }

        public int? NumberOfSeasons { get; set; }

        public int? NumberOfEpisodes { get; set; }

        public string? Status { get; set; }

        public int? TMDBId { get; set; }

        // Navigation properties
        public ICollection<TVShowGenre> TVShowGenres { get; set; }
        public ICollection<TVShowActor> TVShowActors { get; set; }
        public ICollection<UserTVShow> UserTVShows { get; set; }

        // Computed properties
        public string FullPosterUrl => string.IsNullOrEmpty(PosterPath)
            ? "https://picsum.photos/300/450?random=" + Id
            : PosterPath;

        public string FullBackdropUrl => string.IsNullOrEmpty(BackdropPath)
            ? "https://picsum.photos/1920/1080?random=" + Id
            : BackdropPath;

        public string DisplayStatus => Status ?? "Returning Series";
        public int DisplaySeasons => NumberOfSeasons ?? 1;
        public int DisplayEpisodes => NumberOfEpisodes ?? 0;
    }

    // ===== TV SHOW GENRE JUNCTION =====
    public class TVShowGenre
    {
        public int TVShowId { get; set; }
        public TVShow TVShow { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }

    // ===== TV SHOW ACTOR JUNCTION =====
    public class TVShowActor
    {
        public int TVShowId { get; set; }
        public TVShow TVShow { get; set; }
        public int ActorId { get; set; }
        public Actor Actor { get; set; }
        public string? Character { get; set; }
        public int? EpisodeCount { get; set; }
    }

    // ===== USER MOVIE (for tracking) =====
    public class UserMovie
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public bool IsWatched { get; set; }
        public bool IsFavorite { get; set; }
        public int? UserRating { get; set; }
        public DateTime? WatchedDate { get; set; }
    }

    // ===== USER TV SHOW (for tracking) =====
    public class UserTVShow
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int TVShowId { get; set; }
        public TVShow TVShow { get; set; }
        public bool IsWatched { get; set; }
        public bool IsFavorite { get; set; }
        public int? UserRating { get; set; }
        public DateTime? WatchedDate { get; set; }

        // Progress tracking properties
        public int? CurrentSeason { get; set; }
        public int? CurrentEpisode { get; set; }
        public DateTime? LastWatched { get; set; }
    }

    // ===== USER WATCHED TV SHOW (separate tracking) =====
    public class UserWatchedTVShow
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int TVShowId { get; set; }
        public TVShow TVShow { get; set; }
        public DateTime? WatchedDate { get; set; }
        public int? CurrentSeason { get; set; }
        public int? CurrentEpisode { get; set; }
    }

    // ===== USER FAVORITE TV SHOW (separate tracking) =====
    public class UserFavoriteTVShow
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int TVShowId { get; set; }
        public TVShow TVShow { get; set; }
    }
    public class NewsArticle
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Summary { get; set; }

        public string Content { get; set; }

        public string ImageUrl { get; set; }

        public string Category { get; set; }

        public DateTime PublishedDate { get; set; }

        public string Author { get; set; }

        public int Views { get; set; }

        public bool IsFeatured { get; set; }
    }

    public class NewsletterSubscriber
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public DateTime SubscribedDate { get; set; }

        public bool IsActive { get; set; }
    }
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string ImageUrl { get; set; }

        public string Category { get; set; }

        public double Rating { get; set; }

        public int ReviewCount { get; set; }

        public int StockQuantity { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsNew { get; set; }

        public bool IsOnSale { get; set; }

        public DateTime CreatedDate { get; set; }
    }

    public class CartItem
    {
        public int Id { get; set; }

        public string CartId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }

        public DateTime AddedDate { get; set; }
    }
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        public string Response { get; set; }

        public DateTime? ResponseDate { get; set; }
    }
}