using MyRatings.API.DTOs;

namespace MyRatings.API.Services;

public interface IMovieService
{
    PagedResponse<MovieResponse> GetMovies(MovieQueryParameters query);
    MovieDetailResponse? GetMovieById(Guid id);
    MovieResponse CreateMovie(CreateMovieRequest request);
    MovieResponse? UpdateMovie(Guid id, UpdateMovieRequest request);
    bool DeleteMovie(Guid id);
    RatingResponse? AddRating(Guid movieId, CreateRatingRequest request);
    bool DeleteRating(Guid movieId, Guid ratingId);
    List<string> GetGenres();
}
