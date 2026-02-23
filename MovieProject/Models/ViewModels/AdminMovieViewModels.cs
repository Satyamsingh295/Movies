using Microsoft.AspNetCore.Http;
using MovieApp.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models.ViewModels
{
    public class AdminMovieIndexViewModel
    {
        public List<Movie> Movies { get; set; }
        public List<Genre> Genres { get; set; }
        public string SearchString { get; set; }
        public int? SelectedGenreId { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class AdminMovieViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 1)]
        [Display(Name = "Movie Title")]
        public string Title { get; set; }

        [Display(Name = "Tagline")]
        [StringLength(500)]
        public string Tagline { get; set; }

        [Display(Name = "Overview")]
        [DataType(DataType.MultilineText)]
        public string Overview { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Runtime (minutes)")]
        [Range(1, 500)]
        public int? Runtime { get; set; }

        [Display(Name = "Rating")]
        [Range(0, 10)]
        public double? VoteAverage { get; set; }

        [Display(Name = "Vote Count")]
        [Range(0, int.MaxValue)]
        public int? VoteCount { get; set; }

        [Display(Name = "TMDB ID")]
        public int? TMDBId { get; set; }

        // Image uploads
        [Display(Name = "Poster Image")]
        public IFormFile PosterImage { get; set; }

        [Display(Name = "Backdrop Image")]
        public IFormFile BackdropImage { get; set; }

        // Existing image paths
        public string ExistingPosterPath { get; set; }
        public string ExistingBackdropPath { get; set; }

        // Genre selection
        [Display(Name = "Genres")]
        public int[] SelectedGenreIds { get; set; }

        // Actors
        public List<ActorViewModel> Actors { get; set; } = new List<ActorViewModel>();
    }

    public class ActorViewModel
    {
        [Required(ErrorMessage = "Actor name is required")]
        [Display(Name = "Actor Name")]
        public string Name { get; set; }

        [Display(Name = "Character Name")]
        public string Character { get; set; }

        [Display(Name = "Biography")]
        [DataType(DataType.MultilineText)]
        public string Biography { get; set; }

        [Display(Name = "Profile Image")]
        public string ProfilePath { get; set; }
    }
}