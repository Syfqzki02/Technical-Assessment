using BookingProject.Models;

namespace BookingProject.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        
        // Bonus feature: Get available rooms by date range
        Task<IEnumerable<Room>> GetAvailableRoomsByDateAsync(DateTime checkIn, DateTime checkOut);
    }
}