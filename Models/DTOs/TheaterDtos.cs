namespace CineVerse.Models.DTOs;

public record TheaterDto(
    int Id,
    string Name,
    string Address,
    string City,
    string State,
    string ZipCode,
    string PhoneNumber,
    List<ScreenDto> Screens
);

public record CreateTheaterDto(
    string Name,
    string Address,
    string City,
    string State,
    string ZipCode,
    string PhoneNumber
);

public record UpdateTheaterDto(
    string? Name,
    string? Address,
    string? City,
    string? State,
    string? ZipCode,
    string? PhoneNumber
);

public record ScreenDto(
    int Id,
    int TheaterId,
    string Name,
    int TotalSeats,
    string Type,
    string TheaterName
);

public record CreateScreenDto(
    int TheaterId,
    string Name,
    int TotalSeats,
    string Type
);

public record UpdateScreenDto(
    string? Name,
    int? TotalSeats,
    string? Type
);