using MovieApp.Models.Entities;

namespace MovieApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Make sure database is created
            context.Database.EnsureCreated();

            // Check if we already have movies
            if (context.Movies.Any())
            {
                return; // Database already has data
            }

            // Add sample movies
            var movies = new Movie[]
            {
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    Overview = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                    ReleaseDate = new DateTime(1994, 9, 23),
                    VoteAverage = 9.3,
                    PosterPath = "/images/shawshank.jpg"
                },
                new Movie
                {
                    Title = "The Godfather",
                    Overview = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                    ReleaseDate = new DateTime(1972, 3, 24),
                    VoteAverage = 9.2,
                    PosterPath = "/images/godfather.jpg"
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    Overview = "When the menace known as the Joker emerges from his mysterious past, he wreaks havoc and chaos on the people of Gotham.",
                    ReleaseDate = new DateTime(2008, 7, 18),
                    VoteAverage = 9.0,
                    PosterPath = "/images/darkknight.jpg"
                },
                new Movie
                {
                    Title = "Pulp Fiction",
                    Overview = "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.",
                    ReleaseDate = new DateTime(1994, 10, 14),
                    VoteAverage = 8.9,
                    PosterPath = "/images/pulpfiction.jpg"
                }
            };

            foreach (var movie in movies)
            {
                context.Movies.Add(movie);
            }

            // Add sample TV shows
            var tvShows = new TVShow[]
            {
                new TVShow
                {
                    Title = "Breaking Bad",
                    Overview = "A high school chemistry teacher diagnosed with inoperable cancer turns to manufacturing and selling methamphetamine.",
                    FirstAirDate = new DateTime(2008, 1, 20),
                    VoteAverage = 9.5,
                    PosterPath = "/images/breakingbad.jpg"
                },
                new TVShow
                {
                    Title = "Game of Thrones",
                    Overview = "Nine noble families fight for control over the lands of Westeros, while an ancient enemy returns after being dormant for millennia.",
                    FirstAirDate = new DateTime(2011, 4, 17),
                    VoteAverage = 9.3,
                    PosterPath = "/images/got.jpg"
                }
            };

            foreach (var show in tvShows)
            {
                context.TVShows.Add(show);
            }

            // Add sample actors
            var actors = new Actor[]
            {
                new Actor { Name = "Leonardo DiCaprio", ProfilePath = "/images/leo.jpg" },
                new Actor { Name = "Tom Hanks", ProfilePath = "/images/tom.jpg" },
                new Actor { Name = "Robert De Niro", ProfilePath = "/images/deniro.jpg" },
                new Actor { Name = "Morgan Freeman", ProfilePath = "/images/morgan.jpg" }
            };

            foreach (var actor in actors)
            {
                context.Actors.Add(actor);
            }

            // Save all changes
            context.SaveChanges();
        }
    }
}