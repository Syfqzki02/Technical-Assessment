using Microsoft.EntityFrameworkCore;
using BookingProject.Data;
using BookingProject.Models;

namespace BookingProject.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDatabase _context;

        public RoomService(AppDatabase context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _context.Rooms.ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsByDateAsync(DateTime checkIn, DateTime checkOut)
        {
            // Find rooms with conflicting bookings
            var bookedRoomIds = await _context.Bookings
                .Where(b => b.CheckinDate < checkOut && b.CheckOutDate > checkIn)
                .Select(b => b.RoomId)
                .Distinct()
                .ToListAsync();

            // Return rooms that are not in the bookedRoomIds list
            return await _context.Rooms
                .Where(r => !bookedRoomIds.Contains(r.Id))
                .ToListAsync();
        }
    }
}