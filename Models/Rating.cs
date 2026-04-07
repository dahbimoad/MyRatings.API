namespace MyRatings.API.Models;

public class Rating
{
    public Guid Id { get; set; }
    public Guid MovieId { get; set; }
    public double Score { get; set; }
    public string Review { get; set; } = string.Empty;
    public string ReviewerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
