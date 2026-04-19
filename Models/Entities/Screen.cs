namespace CineVerse.Models.Entities;

public class Screen
{
    public int Id { get; set; }
    public int TheaterId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TotalSeats { get; set; }
    public ScreenType Type { get; set; }
    
    // Navigation properties
    public Theater Theater { get; set; } = null!;
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<ShowTime> ShowTimes { get; set; } = new List<ShowTime>();
}

public enum ScreenType
{
    Standard,
    IMAX,
    Dolby,
    ThreeD
}