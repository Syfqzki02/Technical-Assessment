using Microsoft.AspNetCore.Mvc;
using BookingProject.Models;
using BookingProject.Services;

namespace BookingProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // REQUIRED: GET /api/rooms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms); 
        }

        // BONUS: GET /api/rooms/available?checkIn=...&checkOut=...
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<Room>>> GetAvailableRooms(
            [FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        {
            if (checkIn >= checkOut)
            {
                return BadRequest("Check-out date must be after Check-in date.");
            }
            
            var availableRooms = await _roomService.GetAvailableRoomsByDateAsync(checkIn, checkOut);
            return Ok(availableRooms);
        }
    }
}