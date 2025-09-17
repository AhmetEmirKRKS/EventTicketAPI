using EventTicketAPI.DTOs;
using EventTicketAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventTicketAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto bookingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); //User -> ControllerBase abstract sınıfından bize gelen hazır bir property'dir
            if(userId == null)
            {
                return Unauthorized();
            }

            var newBooking = await _bookingService.CreateBookingAsync(bookingDto, userId);

            if(newBooking == null)
            {
                return BadRequest(new { Message = "Rezervasyon oluşturulamadı.Etkinlik bulunamadı veya yeterli bilet yok" });
            }

            return CreatedAtAction(nameof(GetBookingById), new { id = newBooking.Id }, newBooking);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var booking = await _bookingService.GetBookingByIdAsync(id, userId);

            if(booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }
    }
}
