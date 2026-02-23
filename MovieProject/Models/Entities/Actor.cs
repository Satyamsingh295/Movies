using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MovieApp.Models.Entities
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Biography { get; set; }
        public DateTime? Birthday { get; set; }
        public string? PlaceOfBirth { get; set; }
        public string? ProfilePath { get; set; }
        public int? TMDBPersonId { get; set; }

        // Navigation properties
        public ICollection<MovieActor> MovieActors { get; set; }
        public ICollection<TVShowActor> TVShowActors { get; set; }  // ← ADD THIS
    }
}