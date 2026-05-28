using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExampleTest2.Entities;

[Table("Booking_Services")]
[PrimaryKey(nameof(BookingId), nameof(ServiceId))]
public class BookingService
{
    [ForeignKey(nameof(Booking))]
    public int BookingId { get; set; }

    [ForeignKey(nameof(Service))]
    public int ServiceId { get; set; }

    public DateOnly ServiceDate { get; set; }

    public Booking Booking { get; set; } = null!;

    public Service Service { get; set; } = null!;
}
