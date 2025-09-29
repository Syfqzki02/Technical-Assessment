using BookingProject.Models;

namespace BookingProject.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        
        // Returns the new Booking object or null if the room is unavailable/invalid
        Task<Booking?> CreateBookingAsync(Booking booking); 
    }
}