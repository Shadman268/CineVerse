namespace CineVerse.Models.DTOs;

// Generic API Response wrapper
public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    List<string>? Errors = null
);

public record ApiResponse(
    bool Success,
    string Message,
    List<string>? Errors = null
);

// Pagination
public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    bool HasNextPage,
    bool HasPreviousPage
);

public record PaginationRequest(
    int PageNumber = 1,
    int PageSize = 10
);

// Authentication
public record AuthResponse(
    string Token,
    DateTime Expires,
    UserDto User
);

// Dashboard DTOs
public record DashboardStatsDto(
    int TotalMovies,
    int TotalTheaters,
    int TotalBookings,
    decimal TotalRevenue,
    int TodaysBookings,
    decimal TodaysRevenue
);

public record MovieStatsDto(
    int MovieId,
    string MovieTitle,
    int TotalBookings,
    decimal TotalRevenue,
    decimal AverageRating,
    int TotalSeats,
    int BookedSeats,
    decimal OccupancyRate
);