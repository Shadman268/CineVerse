namespace CineVerse.Models.DTOs;

public record BookingDto(
    int Id,
    string BookingNumber,
    int UserId,
    UserDto User,
    MovieDto Movie,
    ShowTimeDto ShowTime,
    List<SeatDetailDto> Seats,
    decimal TotalAmount,
    string Status,
    DateTime BookingDate,
    PaymentDto? Payment
);

public record CreateBookingDto(
    int ShowTimeId,
    List<int> SeatIds
);

public record BookingConfirmationDto(
    string BookingNumber,
    string MovieTitle,
    DateTime ShowTime,
    string TheaterName,
    string ScreenName,
    List<SeatDetailDto> Seats,
    decimal TotalAmount,
    string QRCode,
    string Status
);

public record BookingSummaryDto(
    int Id,
    string BookingNumber,
    string MovieTitle,
    DateTime ShowTime,
    string TheaterName,
    int SeatCount,
    decimal TotalAmount,
    string Status,
    DateTime BookingDate
);

public record BookingSearchDto(
    int? UserId,
    string? BookingNumber,
    DateTime? FromDate,
    DateTime? ToDate,
    string? Status
);

public record CancelBookingDto(
    int BookingId,
    string Reason
);