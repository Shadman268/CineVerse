namespace CineVerse.Models.Entities;

public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionId { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Booking Booking { get; set; } = null!;
}

public enum PaymentMethod
{
    CreditCard,
    DebitCard,
    UPI,
    NetBanking,
    Wallet
}

public enum PaymentStatus
{
    Pending,
    Success,
    Failed,
    Refunded
}