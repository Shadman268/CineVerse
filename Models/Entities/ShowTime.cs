namespace CineVerse.Models.Entities;

public class ShowTime
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int ScreenId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Movie Movie { get; set; } = null!;
    public Screen Screen { get; set; } = null!;
    public ICollection<ShowTimeSeat> ShowTimeSeats { get; set; } = new List<ShowTimeSeat>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}