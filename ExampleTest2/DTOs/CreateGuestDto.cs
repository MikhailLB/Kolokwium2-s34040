namespace ExampleTest2.DTOs;

public class CreateGuestDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public CreateBookingDto Booking { get; set; } = null!;
}

public class CreateBookingDto
{
    public int RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
}
