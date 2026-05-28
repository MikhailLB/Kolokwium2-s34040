using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExampleTest2.Entities;

[Table("Guests")]
public class Guest
{
    [Key]
    public int GuestId { get; set; }

    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [MaxLength(9)]
    public string Phone { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = null!;
}
