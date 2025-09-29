using System.ComponentModel.DataAnnotations;

namespace BookingProject.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public required string GuestName { get; set; }

        public int RoomId { get; set; }

        public DateTime CheckinDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public Room Room { get; set; } = null!;
    }
}