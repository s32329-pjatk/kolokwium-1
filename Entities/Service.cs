using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication.Entities;

public sealed class Service
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Precision(10, 2)]
    public decimal Price { get; set; } = decimal.Zero;

    [Required]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;

    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
}
