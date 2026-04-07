using MyRatings.API.DTOs;
using MyRatings.API.Models;

namespace MyRatings.API.Services;

public class MovieService : IMovieService
{
    private static readonly List<Movie> _movies = InitializeSeedData();

    // ──────────────────────────── GET ALL (paged, filtered, sorted) ────────────────────────────

    public PagedResponse<MovieResponse> GetMovies(MovieQueryParameters query)
    {
        var movies = _movies.AsEnumerable();

        // ── Filtering ──
        if (!string.IsNullOrWhiteSpace(query.Search))
            movies = movies.Where(m => m.Title.Contains(query.Search, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(query.Genre))
            movies = movies.Where(m => m.Genre.Equals(query.Genre, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(query.Director))
            movies = movies.Where(m => m.Director.Contains(query.Director, StringComparison.OrdinalIgnoreCase));

        if (query.MinYear.HasValue)
            movies = movies.Where(m => m.ReleaseYear >= query.MinYear.Value);

        if (query.MaxYear.HasValue)
            movies = movies.Where(m => m.ReleaseYear <= query.MaxYear.Value);

        if (query.MinRating.HasValue)
            movies = movies.Where(m => m.AverageRating >= query.MinRating.Value);

        // ── Sorting ──
        movies = ApplySorting(movies, query.SortBy, query.SortDirection);

        // ── Pagination ──
        var totalCount = movies.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var paged = movies
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new PagedResponse<MovieResponse>
        {
            Data = paged,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    // ──────────────────────────── GET BY ID ────────────────────────────

    public MovieDetailResponse? GetMovieById(Guid id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        return movie is null ? null : MapToDetailResponse(movie);
    }

    // ──────────────────────────── CREATE ────────────────────────────

    public MovieResponse CreateMovie(CreateMovieRequest request)
    {
        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Genre = request.Genre.Trim(),
            Director = request.Director.Trim(),
            ReleaseYear = request.ReleaseYear,
            Description = request.Description.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _movies.Add(movie);
        return MapToResponse(movie);
    }

    // ──────────────────────────── UPDATE ────────────────────────────

    public MovieResponse? UpdateMovie(Guid id, UpdateMovieRequest request)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie is null) return null;

        if (request.Title is not null) movie.Title = request.Title.Trim();
        if (request.Genre is not null) movie.Genre = request.Genre.Trim();
        if (request.Director is not null) movie.Director = request.Director.Trim();
        if (request.ReleaseYear.HasValue) movie.ReleaseYear = request.ReleaseYear.Value;
        if (request.Description is not null) movie.Description = request.Description.Trim();
        movie.UpdatedAt = DateTime.UtcNow;

        return MapToResponse(movie);
    }

    // ──────────────────────────── DELETE ────────────────────────────

    public bool DeleteMovie(Guid id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie is null) return false;

        _movies.Remove(movie);
        return true;
    }

    // ──────────────────────────── ADD RATING ────────────────────────────

    public RatingResponse? AddRating(Guid movieId, CreateRatingRequest request)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == movieId);
        if (movie is null) return null;

        var rating = new Rating
        {
            Id = Guid.NewGuid(),
            MovieId = movieId,
            Score = request.Score,
            Review = request.Review.Trim(),
            ReviewerName = request.ReviewerName.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        movie.Ratings.Add(rating);
        return MapToRatingResponse(rating);
    }

    // ──────────────────────────── DELETE RATING ────────────────────────────

    public bool DeleteRating(Guid movieId, Guid ratingId)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == movieId);
        var rating = movie?.Ratings.FirstOrDefault(r => r.Id == ratingId);
        if (rating is null) return false;

        movie!.Ratings.Remove(rating);
        return true;
    }

    // ──────────────────────────── GET GENRES ────────────────────────────

    public List<string> GetGenres()
    {
        return _movies
            .Select(m => m.Genre)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g)
            .ToList();
    }

    // ══════════════════════════════════════════════════════════════════
    //  PRIVATE HELPERS
    // ══════════════════════════════════════════════════════════════════

    private static IEnumerable<Movie> ApplySorting(IEnumerable<Movie> movies, string sortBy, string direction)
    {
        var isDescending = direction.Equals("desc", StringComparison.OrdinalIgnoreCase);

        return sortBy.ToLowerInvariant() switch
        {
            "title" => isDescending ? movies.OrderByDescending(m => m.Title) : movies.OrderBy(m => m.Title),
            "genre" => isDescending ? movies.OrderByDescending(m => m.Genre) : movies.OrderBy(m => m.Genre),
            "releaseyear" => isDescending ? movies.OrderByDescending(m => m.ReleaseYear) : movies.OrderBy(m => m.ReleaseYear),
            "averagerating" => isDescending ? movies.OrderByDescending(m => m.AverageRating) : movies.OrderBy(m => m.AverageRating),
            "director" => isDescending ? movies.OrderByDescending(m => m.Director) : movies.OrderBy(m => m.Director),
            _ => isDescending ? movies.OrderByDescending(m => m.CreatedAt) : movies.OrderBy(m => m.CreatedAt)
        };
    }

    private static MovieResponse MapToResponse(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        Director = movie.Director,
        ReleaseYear = movie.ReleaseYear,
        Description = movie.Description,
        AverageRating = movie.AverageRating,
        TotalRatings = movie.TotalRatings,
        CreatedAt = movie.CreatedAt,
        UpdatedAt = movie.UpdatedAt
    };

    private static MovieDetailResponse MapToDetailResponse(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        Director = movie.Director,
        ReleaseYear = movie.ReleaseYear,
        Description = movie.Description,
        AverageRating = movie.AverageRating,
        TotalRatings = movie.TotalRatings,
        CreatedAt = movie.CreatedAt,
        UpdatedAt = movie.UpdatedAt,
        Ratings = movie.Ratings.Select(MapToRatingResponse).ToList()
    };

    private static RatingResponse MapToRatingResponse(Rating rating) => new()
    {
        Id = rating.Id,
        Score = rating.Score,
        Review = rating.Review,
        ReviewerName = rating.ReviewerName,
        CreatedAt = rating.CreatedAt
    };

    // ══════════════════════════════════════════════════════════════════
    //  SEED DATA
    // ══════════════════════════════════════════════════════════════════

    private static List<Movie> InitializeSeedData()
    {
        var now = DateTime.UtcNow;

        var movies = new List<Movie>
        {
            new()
            {
                Id = Guid.NewGuid(), Title = "The Shawshank Redemption", Genre = "Drama",
                Director = "Frank Darabont", ReleaseYear = 1994,
                Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                CreatedAt = now.AddDays(-30), UpdatedAt = now.AddDays(-30)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "The Dark Knight", Genre = "Action",
                Director = "Christopher Nolan", ReleaseYear = 2008,
                Description = "When the menace known as the Joker wreaks havoc on Gotham, Batman must accept one of the greatest psychological tests of his ability to fight injustice.",
                CreatedAt = now.AddDays(-28), UpdatedAt = now.AddDays(-28)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Inception", Genre = "Sci-Fi",
                Director = "Christopher Nolan", ReleaseYear = 2010,
                Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                CreatedAt = now.AddDays(-26), UpdatedAt = now.AddDays(-26)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Pulp Fiction", Genre = "Crime",
                Director = "Quentin Tarantino", ReleaseYear = 1994,
                Description = "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.",
                CreatedAt = now.AddDays(-24), UpdatedAt = now.AddDays(-24)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "The Godfather", Genre = "Crime",
                Director = "Francis Ford Coppola", ReleaseYear = 1972,
                Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant youngest son.",
                CreatedAt = now.AddDays(-22), UpdatedAt = now.AddDays(-22)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Interstellar", Genre = "Sci-Fi",
                Director = "Christopher Nolan", ReleaseYear = 2014,
                Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                CreatedAt = now.AddDays(-20), UpdatedAt = now.AddDays(-20)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Forrest Gump", Genre = "Drama",
                Director = "Robert Zemeckis", ReleaseYear = 1994,
                Description = "The presidencies of Kennedy and Johnson through the eyes of an Alabama man with an IQ of 75.",
                CreatedAt = now.AddDays(-18), UpdatedAt = now.AddDays(-18)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "The Matrix", Genre = "Sci-Fi",
                Director = "The Wachowskis", ReleaseYear = 1999,
                Description = "A computer programmer discovers that reality as he knows it is a simulation created by machines.",
                CreatedAt = now.AddDays(-16), UpdatedAt = now.AddDays(-16)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Gladiator", Genre = "Action",
                Director = "Ridley Scott", ReleaseYear = 2000,
                Description = "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family.",
                CreatedAt = now.AddDays(-14), UpdatedAt = now.AddDays(-14)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Parasite", Genre = "Thriller",
                Director = "Bong Joon-ho", ReleaseYear = 2019,
                Description = "Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.",
                CreatedAt = now.AddDays(-12), UpdatedAt = now.AddDays(-12)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Fight Club", Genre = "Drama",
                Director = "David Fincher", ReleaseYear = 1999,
                Description = "An insomniac office worker and a devil-may-care soap maker form an underground fight club.",
                CreatedAt = now.AddDays(-10), UpdatedAt = now.AddDays(-10)
            },
            new()
            {
                Id = Guid.NewGuid(), Title = "Whiplash", Genre = "Drama",
                Director = "Damien Chazelle", ReleaseYear = 2014,
                Description = "A promising young drummer enrolls at a cut-throat music conservatory where his dreams of greatness are mentored by an instructor who will stop at nothing.",
                CreatedAt = now.AddDays(-8), UpdatedAt = now.AddDays(-8)
            }
        };

        // Add seed ratings
        var rng = new Random(42);
        string[] reviewers = ["Alice", "Bob", "Charlie", "Diana", "Ethan", "Fiona"];
        string[] reviews =
        [
            "Absolutely loved it!", "A masterpiece of cinema.", "Good but could be better.",
            "One of the best movies I have ever seen.", "Decent watch, nothing special.",
            "Highly recommended!", "A bit overrated in my opinion.", "Brilliant storytelling.",
            "Would watch again.", "Not my cup of tea."
        ];

        foreach (var movie in movies)
        {
            var ratingCount = rng.Next(2, 6);
            for (var i = 0; i < ratingCount; i++)
            {
                movie.Ratings.Add(new Rating
                {
                    Id = Guid.NewGuid(),
                    MovieId = movie.Id,
                    Score = Math.Round(rng.NextDouble() * 4 + 6, 1),   // 6.0 – 10.0
                    Review = reviews[rng.Next(reviews.Length)],
                    ReviewerName = reviewers[rng.Next(reviewers.Length)],
                    CreatedAt = movie.CreatedAt.AddDays(rng.Next(1, 10))
                });
            }
        }

        return movies;
    }
}
