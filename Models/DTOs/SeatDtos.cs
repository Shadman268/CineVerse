namespace CineVerse.Models.DTOs;

public record SeatDto(
    int Id,
    int ScreenId,
    string RowName,
    int SeatNumber,
    string Type
);

public record CreateSeatsDto(
    int ScreenId,
    List<SeatConfiguration> Seats
);

public record SeatConfiguration(
    string RowName,
    int SeatNumber,
    string Type
);

public record SeatDetailDto(
    int Id,
    string RowName,
    int SeatNumber,
    string Type,
    decimal Price,
    string Status
);

public record SeatMapDto(
    int ScreenId,
    string ScreenName,
    int TotalSeats,
    List<SeatRowDto> Rows
);

public record SeatRowDto(
    string RowName,
    List<SeatDetailDto> Seats
);