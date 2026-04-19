namespace CineVerse.Models.DTOs;

public record PaymentDto(
    int Id,
    int BookingId,
    decimal Amount,
    string Method,
    string Status,
    string? TransactionId,
    DateTime PaymentDate
);

public record ProcessPaymentDto(
    int BookingId,
    string PaymentMethod,
    string? CardNumber,
    string? CardHolderName,
    string? ExpiryDate,
    string? CVV,
    string? UPIId
);

public record PaymentRequestDto(
    int BookingId,
    decimal Amount,
    string Method
);

public record PaymentResponseDto(
    int PaymentId,
    string TransactionId,
    string Status,
    string? PaymentUrl,
    DateTime PaymentDate
);

public record RefundDto(
    int PaymentId,
    decimal RefundAmount,
    string Reason
);

public record PaymentStatusDto(
    int PaymentId,
    string Status,
    string? TransactionId,
    decimal Amount,
    DateTime PaymentDate,
    string? FailureReason
);