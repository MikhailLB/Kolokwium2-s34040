using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExampleTest2.Entities;

[Table("Rooms")]
public class Room
{
    [Key]
    public int RoomId { get; set; }

    public int RoomNumber { get; set; }

    [MaxLength(100)]
    public string Type { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    [Precision(10, 2)]
    public decimal PricePerNight { get; set; }

    [MaxLength(100)]
    public string Status { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = null!;
}
