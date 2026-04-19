namespace CineVerse.Models.DTOs;

public record ShowTimeDto(
    int Id,
    int MovieId,
    string MovieTitle,
    int ScreenId,
    string ScreenName,
    string TheaterName,
    DateTime StartTime,
    DateTime EndTime,
    decimal BasePrice,
    int AvailableSeats,
    bool IsActive
);

public record CreateShowTimeDto(
    int MovieId,
    int ScreenId,
    DateTime StartTime,
    decimal BasePrice
);

public record UpdateShowTimeDto(
    DateTime? StartTime,
    decimal? BasePrice,
    bool? IsActive
);

public record ShowTimeDetailsDto(
    int Id,
    MovieDto Movie,
    ScreenDto Screen,
    DateTime StartTime,
    DateTime EndTime,
    decimal BasePrice,
    int AvailableSeats,
    SeatMapDto SeatMap
);

public record ShowTimeSearchDto(
    int? MovieId,
    int? TheaterId,
    int? ScreenId,
    DateTime? Date,
    string? City,
    bool? IsActive
);