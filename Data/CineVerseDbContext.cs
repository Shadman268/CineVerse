using CineVerse.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.Data;

public class CineVerseDbContext : DbContext
{
    public CineVerseDbContext(DbContextOptions<CineVerseDbContext> options) 
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Theater> Theaters { get; set; }
    public DbSet<Screen> Screens { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<ShowTime> ShowTimes { get; set; }
    public DbSet<ShowTimeSeat> ShowTimeSeats { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingSeat> BookingSeats { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(15);
            entity.Property(e => e.Role).HasConversion<int>();
        });

        // Movie configuration
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Genre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Language).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Rating).HasPrecision(3, 1);
            entity.Property(e => e.Director).HasMaxLength(200);
            entity.Property(e => e.PosterUrl).HasMaxLength(500);
            entity.Property(e => e.TrailerUrl).HasMaxLength(500);
            entity.HasIndex(e => e.Title);
            entity.HasIndex(e => e.Genre);
            entity.HasIndex(e => e.ReleaseDate);
        });

        // Theater configuration
        modelBuilder.Entity<Theater>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.State).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ZipCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.PhoneNumber).HasMaxLength(15);
            entity.HasIndex(e => e.City);
        });

        // Screen configuration
        modelBuilder.Entity<Screen>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).HasConversion<int>();
            entity.HasOne(s => s.Theater)
                  .WithMany(t => t.Screens)
                  .HasForeignKey(s => s.TheaterId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.TheaterId);
        });

        // Seat configuration
        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RowName).IsRequired().HasMaxLength(5);
            entity.Property(e => e.Type).HasConversion<int>();
            entity.HasOne(s => s.Screen)
                  .WithMany(sc => sc.Seats)
                  .HasForeignKey(s => s.ScreenId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ScreenId, e.RowName, e.SeatNumber }).IsUnique();
            entity.HasIndex(e => e.ScreenId);
        });

        // ShowTime configuration
        modelBuilder.Entity<ShowTime>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BasePrice).HasPrecision(10, 2);
            entity.HasOne(st => st.Movie)
                  .WithMany(m => m.ShowTimes)
                  .HasForeignKey(st => st.MovieId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasOne(st => st.Screen)
                  .WithMany(s => s.ShowTimes)
                  .HasForeignKey(st => st.ScreenId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasIndex(e => e.MovieId);
            entity.HasIndex(e => e.ScreenId);
            entity.HasIndex(e => e.StartTime);
        });

        // ShowTimeSeat configuration
        modelBuilder.Entity<ShowTimeSeat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.HasOne(sts => sts.ShowTime)
                  .WithMany(st => st.ShowTimeSeats)
                  .HasForeignKey(sts => sts.ShowTimeId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(sts => sts.Seat)
                  .WithMany(s => s.ShowTimeSeats)
                  .HasForeignKey(sts => sts.SeatId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasIndex(e => new { e.ShowTimeId, e.SeatId }).IsUnique();
            entity.HasIndex(e => e.ShowTimeId);
            entity.HasIndex(e => e.Status);
        });

        // Booking configuration
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.BookingNumber).IsUnique();
            entity.Property(e => e.BookingNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TotalAmount).HasPrecision(10, 2);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.UserId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasOne(b => b.ShowTime)
                  .WithMany(st => st.Bookings)
                  .HasForeignKey(b => b.ShowTimeId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.BookingDate);
        });

        // BookingSeat configuration
        modelBuilder.Entity<BookingSeat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(bs => bs.Booking)
                  .WithMany(b => b.BookingSeats)
                  .HasForeignKey(bs => bs.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(bs => bs.ShowTimeSeat)
                  .WithOne(sts => sts.BookingSeat)
                  .HasForeignKey<BookingSeat>(bs => bs.ShowTimeSeatId)
                  .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade to Restrict
            entity.HasIndex(e => new { e.BookingId, e.ShowTimeSeatId }).IsUnique();
            entity.HasIndex(e => e.BookingId);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasPrecision(10, 2);
            entity.Property(e => e.Method).HasConversion<int>();
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.TransactionId).HasMaxLength(100);
            entity.HasOne(p => p.Booking)
                  .WithOne(b => b.Payment)
                  .HasForeignKey<Payment>(p => p.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.BookingId);
            entity.HasIndex(e => e.TransactionId);
            entity.HasIndex(e => e.Status);
        });
    }
}