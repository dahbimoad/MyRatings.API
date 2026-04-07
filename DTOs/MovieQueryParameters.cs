using System.ComponentModel.DataAnnotations;

namespace MyRatings.API.DTOs;

public class MovieQueryParameters
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    /// <summary>Page number (1-based).</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
    public int Page { get; set; } = 1;

    /// <summary>Number of items per page (max 50).</summary>
    [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 50.")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }

    /// <summary>Search by title (case-insensitive, partial match).</summary>
    public string? Search { get; set; }

    /// <summary>Filter by genre (exact match, case-insensitive).</summary>
    public string? Genre { get; set; }

    /// <summary>Filter by director (case-insensitive, partial match).</summary>
    public string? Director { get; set; }

    /// <summary>Filter movies released on or after this year.</summary>
    public int? MinYear { get; set; }

    /// <summary>Filter movies released on or before this year.</summary>
    public int? MaxYear { get; set; }

    /// <summary>Filter movies with average rating greater than or equal to this value.</summary>
    [Range(0, 10)]
    public double? MinRating { get; set; }

    /// <summary>
    /// Sort field. Allowed values: title, genre, releaseyear, averagerating, createdat.
    /// Default: createdat.
    /// </summary>
    public string SortBy { get; set; } = "createdat";

    /// <summary>Sort direction: asc or desc. Default: desc.</summary>
    public string SortDirection { get; set; } = "desc";
}
