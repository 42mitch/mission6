using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using mission6.Models;

namespace mission6.Data
{
    public static class SeedData
    {
        public static void EnsurePopulated(IServiceProvider services)
        {
            var context = services.GetRequiredService<MovieCollectionContext>();

            // Ensures the SQLite DB exists (no migrations required for this approach)
            context.Database.EnsureCreated();

            if (context.Movies.Any())
            {
                return; // already seeded
            }

            context.Movies.AddRange(
                new Movie
                {
                    Category = "Action",
                    Title = "The Dark Knight",
                    Year = 2008,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "Great"
                },
                new Movie
                {
                    Category = "Sci-Fi",
                    Title = "Interstellar",
                    Year = 2014,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = null,      // optional
                    LentTo = "No one",
                    Notes = "Space"
                },
                new Movie
                {
                    Category = "Comedy",
                    Title = "The Princess Bride",
                    Year = 1987,
                    Director = "Rob Reiner",
                    Rating = "PG",
                    Edited = true,
                    LentTo = null,
                    Notes = "Classic"
                }
            );

            context.SaveChanges();
        }
    }
}