using System.ComponentModel.DataAnnotations;

namespace MyRatings.API.DTOs;

/// <summary>
/// Request body for creating a new movie.
/// </summary>
public class CreateMovieRequest
{
    /// <summary>The title of the movie.</summary>
    /// <example>Oppenheimer</example>
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>The genre of the movie.</summary>
    /// <example>Drama</example>
    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(50, ErrorMessage = "Genre must not exceed 50 characters.")]
    public string Genre { get; set; } = string.Empty;

    /// <summary>The director of the movie.</summary>
    /// <example>Christopher Nolan</example>
    [Required(ErrorMessage = "Director is required.")]
    [StringLength(100, ErrorMessage = "Director must not exceed 100 characters.")]
    public string Director { get; set; } = string.Empty;

    /// <summary>The year the movie was released (1888–2100).</summary>
    /// <example>2023</example>
    [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100.")]
    public int ReleaseYear { get; set; }

    /// <summary>A short description or synopsis of the movie.</summary>
    /// <example>The story of American scientist J. Robert Oppenheimer.</example>
    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters.")]
    public string Description { get; set; } = string.Empty;
}
