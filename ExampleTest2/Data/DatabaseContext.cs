using ExampleTest2.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExampleTest2.Data;

public class DatabaseContext : DbContext
{
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<BookingService> BookingServices { get; set; }

    protected DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>().HasData(
            new Guest { GuestId = 1, FirstName = "John", LastName = "Smith", Email = "john.smith@email.com", Phone = "123456789" },
            new Guest { GuestId = 2, FirstName = "Anna", LastName = "Brown", Email = "anna.brown@email.com", Phone = "234567891" }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { RoomId = 1, RoomNumber = 101, Type = "Single", PricePerNight = 120.00m, Status = "Available" },
            new Room { RoomId = 2, RoomNumber = 102, Type = "Double", PricePerNight = 180.00m, Status = "Available" },
            new Room { RoomId = 3, RoomNumber = 103, Type = "Suite", PricePerNight = 250.00m, Status = "Available" }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { ServiceId = 1, Name = "Breakfast", Price = 25.00m, Description = "Continental breakfast" },
            new Service { ServiceId = 2, Name = "Laundry", Price = 15.00m, Description = "Laundry service" },
            new Service { ServiceId = 3, Name = "Airport Pickup", Price = 60.00m, Description = "Airport transfer" }
        );

        modelBuilder.Entity<Booking>().HasData(
            new Booking { BookingId = 1, GuestId = 1, RoomId = 1, CheckIn = new DateOnly(2026, 6, 1), CheckOut = new DateOnly(2026, 6, 5) },
            new Booking { BookingId = 2, GuestId = 2, RoomId = 2, CheckIn = new DateOnly(2026, 6, 3), CheckOut = new DateOnly(2026, 6, 7) }
        );

        modelBuilder.Entity<BookingService>().HasData(
            new BookingService { BookingId = 1, ServiceId = 1, ServiceDate = new DateOnly(2026, 6, 2) },
            new BookingService { BookingId = 1, ServiceId = 2, ServiceDate = new DateOnly(2026, 6, 3) },
            new BookingService { BookingId = 2, ServiceId = 3, ServiceDate = new DateOnly(2026, 6, 3) }
        );
    }
}
