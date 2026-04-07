namespace MyRatings.API.DTOs;

public class MovieResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Director { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public string Description { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int TotalRatings { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class MovieDetailResponse : MovieResponse
{
    public List<RatingResponse> Ratings { get; set; } = [];
}

public class RatingResponse
{
    public Guid Id { get; set; }
    public double Score { get; set; }
    public string Review { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
