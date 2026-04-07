using System.ComponentModel.DataAnnotations;

namespace MyRatings.API.DTOs;

/// <summary>
/// Request body for updating a movie. Only include the fields you want to change.
/// </summary>
public class UpdateMovieRequest
{
    /// <summary>The updated title.</summary>
    /// <example>Inception (Director's Cut)</example>
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string? Title { get; set; }

    /// <summary>The updated genre.</summary>
    /// <example>Sci-Fi</example>
    [StringLength(50, ErrorMessage = "Genre must not exceed 50 characters.")]
    public string? Genre { get; set; }

    /// <summary>The updated director name.</summary>
    /// <example>Christopher Nolan</example>
    [StringLength(100, ErrorMessage = "Director must not exceed 100 characters.")]
    public string? Director { get; set; }

    /// <summary>The updated release year.</summary>
    /// <example>2010</example>
    [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100.")]
    public int? ReleaseYear { get; set; }

    /// <summary>The updated description.</summary>
    /// <example>A mind-bending thriller about dream infiltration.</example>
    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters.")]
    public string? Description { get; set; }
}
