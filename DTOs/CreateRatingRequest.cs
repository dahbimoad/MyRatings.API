using System.ComponentModel.DataAnnotations;

namespace MyRatings.API.DTOs;

/// <summary>
/// Request body for adding a rating to a movie.
/// </summary>
public class CreateRatingRequest
{
    /// <summary>The rating score from 0 to 10.</summary>
    /// <example>8.5</example>
    [Required(ErrorMessage = "Score is required.")]
    [Range(0.0, 10.0, ErrorMessage = "Score must be between 0 and 10.")]
    public double Score { get; set; }

    /// <summary>An optional written review.</summary>
    /// <example>An absolute masterpiece!</example>
    [StringLength(500, ErrorMessage = "Review must not exceed 500 characters.")]
    public string Review { get; set; } = string.Empty;

    /// <summary>The name of the person submitting the rating.</summary>
    /// <example>John</example>
    [Required(ErrorMessage = "Reviewer name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Reviewer name must be between 1 and 100 characters.")]
    public string ReviewerName { get; set; } = string.Empty;
}
