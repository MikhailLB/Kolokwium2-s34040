namespace ExampleTest2.DTOs;

public class GuestDto
{
    public int GuestId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public List<BookingDto> Bookings { get; set; } = null!;
}

public class BookingDto
{
    public int BookingId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int RoomNumber { get; set; }
    public List<BookingServiceDto> BookingServices { get; set; } = null!;
}

public class BookingServiceDto
{
    public DateOnly ServiceDate { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}
