using Microsoft.EntityFrameworkCore;
using StudioModel;

namespace StudioModel;

public class StudioContext : DbContext
{
    public StudioContext(DbContextOptions<StudioContext> options)
        : base(options)
    { }

    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Set default schema
        modelBuilder.HasDefaultSchema("Studio");    //--< Put your Schema Name here <<<

        // Apply seed data
        SeedData.Seed(modelBuilder);
    }
}