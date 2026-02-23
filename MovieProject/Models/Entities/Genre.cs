using System.Collections.Generic;

namespace MovieApp.Models.Entities
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? TMDBGenreId { get; set; }

        // Navigation properties
        public ICollection<MovieGenre> MovieGenres { get; set; }
        public ICollection<TVShowGenre> TVShowGenres { get; set; }  // ← ADD THIS
    }
}