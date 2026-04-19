namespace CineVerse.Models.DTOs;

public record RegisterUserDto(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string PhoneNumber
);

public record LoginDto(
    string Email,
    string Password
);

public record UserDto(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Role,
    DateTime CreatedAt
);

public record UpdateUserDto(
    string? FirstName,
    string? LastName,
    string? PhoneNumber
);