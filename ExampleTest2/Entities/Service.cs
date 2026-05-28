using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExampleTest2.Entities;

[Table("Services")]
public class Service
{
    [Key]
    public int ServiceId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    [Precision(10, 2)]
    public decimal Price { get; set; }

    [MaxLength(100)]
    public string Description { get; set; } = null!;

    public ICollection<BookingService> BookingServices { get; set; } = null!;
}
