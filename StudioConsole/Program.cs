using StudioModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var connectionString = config.GetConnectionString("StudioDb");

var options = new DbContextOptionsBuilder<StudioContext>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new StudioContext(options);

// Example query
var actors = db.Actors
    .Include(a => a.Movies)
    .ToList();

foreach (var actor in actors)
{
    Console.WriteLine($"{actor.Name} wrote:");
    foreach (var movie in actor.Movies)
        Console.WriteLine($"   - {movie.Title}");
}