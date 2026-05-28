using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExampleTest2.Entities;

[Table("Bookings")]
public class Booking
{
    [Key]
    public int BookingId { get; set; }

    [ForeignKey(nameof(Guest))]
    public int GuestId { get; set; }

    [ForeignKey(nameof(Room))]
    public int RoomId { get; set; }

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public Guest Guest { get; set; } = null!;

    public Room Room { get; set; } = null!;

    public ICollection<BookingService> BookingServices { get; set; } = null!;
}
