using StudioModel;
using System.Collections.Generic;

namespace StudioModel;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;

    // Navigation
    public ICollection<Actor> Actors { get; set; } = new List<Actor>();
}
