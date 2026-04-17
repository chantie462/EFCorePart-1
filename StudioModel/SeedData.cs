using Microsoft.EntityFrameworkCore;
using StudioModel;
using System.Reflection.Emit;

namespace StudioModel;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actor>().HasData(
            new Actor { ActorId = 1, Name = "Kate Winslet" },
            new Actor { ActorId = 2, Name = "Nicole Kidman" }
        );

        modelBuilder.Entity<Movie>().HasData(
            new Movie { MovieId = 1, Title = "Titanic" },
            new Movie { MovieId = 2, Title = "Moulin Rouge" }
        );

        // Join table seeding
        modelBuilder.Entity<Actor>()
            .HasMany(a => a.Movies)
            .WithMany(b => b.Actors)
            .UsingEntity(j => j.HasData(
                new { ActorsActorId = 1, MoviesMovieId = 1 },
                new { ActorsActorId = 2, MoviesMovieId = 2 }
            ));
    }

