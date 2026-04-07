namespace MyRatings.API.Models;

public class Movie
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Director { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<Rating> Ratings { get; set; } = [];

    public double AverageRating => Ratings.Count != 0 ? Math.Round(Ratings.Average(r => r.Score), 1) : 0;
    public int TotalRatings => Ratings.Count;
}
