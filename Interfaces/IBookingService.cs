using EventTicketAPI.DTOs;

namespace EventTicketAPI.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDto?> CreateBookingAsync(CreateBookingDto bookingDto, string userId);
        Task<IEnumerable<BookingDto>> GetUserBookingsAsync(string userId);
        Task<BookingDto?> GetBookingByIdAsync(int bookingId, string userId);
    }
}
