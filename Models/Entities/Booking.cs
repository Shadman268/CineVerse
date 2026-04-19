namespace CineVerse.Models.Entities;

public class Booking
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int ShowTimeId { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public int? PaymentId { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ShowTime ShowTime { get; set; } = null!;
    public Payment? Payment { get; set; }
    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}

public class BookingSeat
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int ShowTimeSeatId { get; set; }
    
    // Navigation properties
    public Booking Booking { get; set; } = null!;
    public ShowTimeSeat ShowTimeSeat { get; set; } = null!;
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Expired
}