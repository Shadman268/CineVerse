namespace CineVerse.Models.DTOs;

public record MovieDto(
    int Id,
    string Title,
    string Description,
    string Genre,
    int DurationMinutes,
    string Language,
    DateTime ReleaseDate,
    string PosterUrl,
    string TrailerUrl,
    decimal Rating,
    string Director,
    string Cast,
    bool IsActive
);

public record CreateMovieDto(
    string Title,
    string Description,
    string Genre,
    int DurationMinutes,
    string Language,
    DateTime ReleaseDate,
    string PosterUrl,
    string TrailerUrl,
    string Director,
    string Cast
);

public record UpdateMovieDto(
    string? Title,
    string? Description,
    string? Genre,
    int? DurationMinutes,
    string? Language,
    DateTime? ReleaseDate,
    string? PosterUrl,
    string? TrailerUrl,
    decimal? Rating,
    string? Director,
    string? Cast,
    bool? IsActive
);

public record MovieSearchDto(
    string? Title,
    string? Genre,
    string? Language,
    DateTime? FromDate,
    DateTime? ToDate,
    bool? IsActive
);