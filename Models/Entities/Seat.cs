namespace CineVerse.Models.Entities;

public class Seat
{
    public int Id { get; set; }
    public int ScreenId { get; set; }
    public string RowName { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public SeatType Type { get; set; }
    
    // Navigation properties
    public Screen Screen { get; set; } = null!;
    public ICollection<ShowTimeSeat> ShowTimeSeats { get; set; } = new List<ShowTimeSeat>();
}

public enum SeatType
{
    Regular,
    Premium,
    VIP,
    Wheelchair
}