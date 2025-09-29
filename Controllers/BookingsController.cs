using Microsoft.AspNetCore.Mvc;
using BookingProject.Models;
using BookingProject.Services;

namespace BookingProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // REQUIRED: GET /api/bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        // REQUIRED: POST /api/bookings
        [HttpPost]
        public async Task<ActionResult<Booking>> PostBooking(Booking booking)
        {
            var newBooking = await _bookingService.CreateBookingAsync(booking);

            if (newBooking == null)
            {
                // Returns 400 Bad Request
                return BadRequest("Booking failed. The room is either unavailable or the dates are invalid.");
            }

            // Returns 201 Created
            return CreatedAtAction(nameof(GetBookings), new { id = newBooking.Id }, newBooking);
        }
    }
}