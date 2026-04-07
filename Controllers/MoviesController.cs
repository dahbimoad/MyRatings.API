using Microsoft.AspNetCore.Mvc;
using MyRatings.API.DTOs;
using MyRatings.API.Services;

namespace MyRatings.API.Controllers;

/// <summary>
/// Endpoints for managing movies and their ratings.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Movies")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    // ──────────────────────────── GET /api/movies ────────────────────────────

    /// <summary>
    /// Get all movies with pagination, filtering, and sorting.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/movies?page=1&amp;pageSize=5&amp;genre=Sci-Fi&amp;sortBy=averagerating&amp;sortDirection=desc
    ///
    /// **Supported sort fields:** `title`, `genre`, `releaseyear`, `averagerating`, `director`, `createdat`
    ///
    /// **Supported sort directions:** `asc`, `desc`
    /// </remarks>
    /// <param name="query">Query parameters for pagination, filtering, and sorting.</param>
    /// <returns>A paged list of movies.</returns>
    /// <response code="200">Returns the paged list of movies.</response>
    [HttpGet(Name = "GetMovies")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<MovieResponse>>), StatusCodes.Status200OK)]
    public IActionResult GetMovies([FromQuery] MovieQueryParameters query)
    {
        var result = _movieService.GetMovies(query);
        return Ok(ApiResponse<PagedResponse<MovieResponse>>.Ok(result));
    }

    // ──────────────────────────── GET /api/movies/{id} ────────────────────────────

    /// <summary>
    /// Get a single movie by its ID, including all ratings.
    /// </summary>
    /// <param name="id">The unique identifier of the movie.</param>
    /// <returns>The movie with its full rating details.</returns>
    /// <response code="200">Returns the movie with ratings.</response>
    /// <response code="404">Movie not found.</response>
    [HttpGet("{id:guid}", Name = "GetMovieById")]
    [ProducesResponseType(typeof(ApiResponse<MovieDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult GetMovie(Guid id)
    {
        var movie = _movieService.GetMovieById(id);
        if (movie is null)
            return NotFound(ApiResponse.Fail($"Movie with ID '{id}' was not found."));

        return Ok(ApiResponse<MovieDetailResponse>.Ok(movie));
    }

    // ──────────────────────────── POST /api/movies ────────────────────────────

    /// <summary>
    /// Create a new movie.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/movies
    ///     {
    ///         "title": "Oppenheimer",
    ///         "genre": "Drama",
    ///         "director": "Christopher Nolan",
    ///         "releaseYear": 2023,
    ///         "description": "The story of American scientist J. Robert Oppenheimer."
    ///     }
    ///
    /// </remarks>
    /// <param name="request">The movie creation payload.</param>
    /// <returns>The newly created movie.</returns>
    /// <response code="201">Movie created successfully.</response>
    /// <response code="400">Validation error.</response>
    [HttpPost(Name = "CreateMovie")]
    [ProducesResponseType(typeof(ApiResponse<MovieResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public IActionResult CreateMovie([FromBody] CreateMovieRequest request)
    {
        var movie = _movieService.CreateMovie(request);
        return CreatedAtAction(
            nameof(GetMovie),
            new { id = movie.Id },
            ApiResponse<MovieResponse>.Ok(movie, "Movie created successfully."));
    }

    // ──────────────────────────── PUT /api/movies/{id} ────────────────────────────

    /// <summary>
    /// Update an existing movie (partial update — only supply the fields you want to change).
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     PUT /api/movies/{id}
    ///     {
    ///         "title": "Inception (Director's Cut)"
    ///     }
    ///
    /// Fields not included in the body will remain unchanged.
    /// </remarks>
    /// <param name="id">The unique identifier of the movie to update.</param>
    /// <param name="request">The fields to update.</param>
    /// <returns>The updated movie.</returns>
    /// <response code="200">Movie updated successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="404">Movie not found.</response>
    [HttpPut("{id:guid}", Name = "UpdateMovie")]
    [ProducesResponseType(typeof(ApiResponse<MovieResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult UpdateMovie(Guid id, [FromBody] UpdateMovieRequest request)
    {
        var movie = _movieService.UpdateMovie(id, request);
        if (movie is null)
            return NotFound(ApiResponse.Fail($"Movie with ID '{id}' was not found."));

        return Ok(ApiResponse<MovieResponse>.Ok(movie, "Movie updated successfully."));
    }

    // ──────────────────────────── DELETE /api/movies/{id} ────────────────────────────

    /// <summary>
    /// Delete a movie and all its associated ratings.
    /// </summary>
    /// <param name="id">The unique identifier of the movie to delete.</param>
    /// <response code="200">Movie deleted successfully.</response>
    /// <response code="404">Movie not found.</response>
    [HttpDelete("{id:guid}", Name = "DeleteMovie")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult DeleteMovie(Guid id)
    {
        var deleted = _movieService.DeleteMovie(id);
        if (!deleted)
            return NotFound(ApiResponse.Fail($"Movie with ID '{id}' was not found."));

        return Ok(ApiResponse.Ok("Movie deleted successfully."));
    }

    // ──────────────────────────── POST /api/movies/{id}/ratings ────────────────────────────

    /// <summary>
    /// Add a rating to a movie.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/movies/{id}/ratings
    ///     {
    ///         "score": 9.2,
    ///         "review": "An absolute masterpiece!",
    ///         "reviewerName": "John"
    ///     }
    ///
    /// Score must be between **0** and **10**.
    /// </remarks>
    /// <param name="id">The unique identifier of the movie to rate.</param>
    /// <param name="request">The rating payload.</param>
    /// <returns>The newly created rating.</returns>
    /// <response code="201">Rating added successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="404">Movie not found.</response>
    [HttpPost("{id:guid}/ratings", Name = "AddRating")]
    [ProducesResponseType(typeof(ApiResponse<RatingResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult AddRating(Guid id, [FromBody] CreateRatingRequest request)
    {
        var rating = _movieService.AddRating(id, request);
        if (rating is null)
            return NotFound(ApiResponse.Fail($"Movie with ID '{id}' was not found."));

        return CreatedAtAction(
            nameof(GetMovie),
            new { id },
            ApiResponse<RatingResponse>.Ok(rating, "Rating added successfully."));
    }

    // ──────────────────────────── DELETE /api/movies/{movieId}/ratings/{ratingId} ────────────────────────────

    /// <summary>
    /// Delete a specific rating from a movie.
    /// </summary>
    /// <param name="movieId">The unique identifier of the movie.</param>
    /// <param name="ratingId">The unique identifier of the rating to remove.</param>
    /// <response code="200">Rating deleted successfully.</response>
    /// <response code="404">Movie or rating not found.</response>
    [HttpDelete("{movieId:guid}/ratings/{ratingId:guid}", Name = "DeleteRating")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public IActionResult DeleteRating(Guid movieId, Guid ratingId)
    {
        var deleted = _movieService.DeleteRating(movieId, ratingId);
        if (!deleted)
            return NotFound(ApiResponse.Fail("Rating not found."));

        return Ok(ApiResponse.Ok("Rating deleted successfully."));
    }

    // ──────────────────────────── GET /api/movies/genres ────────────────────────────

    /// <summary>
    /// Get all distinct movie genres available in the catalog.
    /// </summary>
    /// <returns>A list of genre names.</returns>
    /// <response code="200">Returns the list of genres.</response>
    [HttpGet("genres", Name = "GetGenres")]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public IActionResult GetGenres()
    {
        var genres = _movieService.GetGenres();
        return Ok(ApiResponse<List<string>>.Ok(genres));
    }
}
