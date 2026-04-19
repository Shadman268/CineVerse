namespace CineVerse.Models.Entities;

public class ShowTimeSeat
{
    public int Id { get; set; }
    public int ShowTimeId { get; set; }
    public int SeatId { get; set; }
    public SeatStatus Status { get; set; } = SeatStatus.Available;
    public decimal Price { get; set; }
    
    // Navigation properties
    public ShowTime ShowTime { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
    public BookingSeat? BookingSeat { get; set; }
}

public enum SeatStatus
{
    Available,
    Reserved,
    Booked,
    Blocked
}