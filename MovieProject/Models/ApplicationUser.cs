using Microsoft.AspNetCore.Identity;
using MovieApp.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public DateTime MemberSince { get; set; } = DateTime.UtcNow;

        // Navigation properties - initialize as empty collections
        public virtual ICollection<UserMovie> UserMovies { get; set; } = new List<UserMovie>();
        public virtual ICollection<UserTVShow> UserTVShows { get; set; } = new List<UserTVShow>();
        public virtual ICollection<UserWatchedMovie> WatchedMovies { get; set; } = new List<UserWatchedMovie>();
        public virtual ICollection<UserFavoriteMovie> FavoriteMovies { get; set; } = new List<UserFavoriteMovie>();
        public virtual ICollection<UserWatchedTVShow> WatchedTVShows { get; set; } = new List<UserWatchedTVShow>();
        public virtual ICollection<UserFavoriteTVShow> FavoriteTVShows { get; set; } = new List<UserFavoriteTVShow>();
    }
}