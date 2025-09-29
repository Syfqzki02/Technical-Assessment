using System.ComponentModel.DataAnnotations;

namespace BookingProject.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public required string Type { get; set; }

        public bool IsAvailable { get; set; } = true; 

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}