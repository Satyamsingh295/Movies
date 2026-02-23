using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieApp.Models;
using MovieApp.Models.Entities;

namespace MovieApp.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ✅ ONLY these Entity classes - NO ViewModels here!
        public DbSet<Movie> Movies { get; set; }
        public DbSet<TVShow> TVShows { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<MovieGenre> MovieGenres { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }
        public DbSet<TVShowGenre> TVShowGenres { get; set; }
        public DbSet<TVShowActor> TVShowActors { get; set; }

        // User interaction tables
        public DbSet<UserMovie> UserMovies { get; set; }
        public DbSet<UserTVShow> UserTVShows { get; set; }
        public DbSet<UserWatchedMovie> UserWatchedMovies { get; set; }
        public DbSet<UserFavoriteMovie> UserFavoriteMovies { get; set; }
        public DbSet<UserWatchedTVShow> UserWatchedTVShows { get; set; }
        public DbSet<UserFavoriteTVShow> UserFavoriteTVShows { get; set; }
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure ONLY Entity classes, NOT ViewModels
            modelBuilder.Entity<MovieGenre>()
                .HasKey(mg => new { mg.MovieId, mg.GenreId });

            modelBuilder.Entity<MovieActor>()
                .HasKey(ma => new { ma.MovieId, ma.ActorId });

            modelBuilder.Entity<TVShowGenre>()
                .HasKey(tg => new { tg.TVShowId, tg.GenreId });

            modelBuilder.Entity<TVShowActor>()
                .HasKey(ta => new { ta.TVShowId, ta.ActorId });

            // Other entity configurations...
        }
    }
}