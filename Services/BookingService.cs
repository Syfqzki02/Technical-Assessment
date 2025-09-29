using Microsoft.EntityFrameworkCore;
using BookingProject.Data;
using BookingProject.Models;

namespace BookingProject.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDatabase _context;

        public BookingService(AppDatabase context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings.Include(b => b.Room).ToListAsync();
        }

        public async Task<Booking?> CreateBookingAsync(Booking booking)
        {
            var room = await _context.Rooms.FindAsync(booking.RoomId);

            // 1. Basic validation and availability check
            if (room == null || booking.CheckOutDate <= booking.CheckinDate || !room.IsAvailable)
            {
                return null;
            }

            // Optional: check for date conflicts just in case (though IsAvailable handles the required rule)
            var hasOverlap = await _context.Bookings
                .Where(b => b.RoomId == booking.RoomId)
                .AnyAsync(b => b.CheckinDate < booking.CheckOutDate && b.CheckOutDate > booking.CheckinDate);

            if (hasOverlap)
            {
                 return null;
            }
            
            // 2. Set IsAvailable = false once the room is booked (Required Rule)
            room.IsAvailable = false;
            
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            
            booking.Room = room; 
            return booking;
        }
    }
}