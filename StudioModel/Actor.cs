using System.Collections.Generic;

namespace StudioModel;

public class Actor
{
    public int ActorId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
