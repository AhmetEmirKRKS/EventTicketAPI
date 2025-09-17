using AutoMapper;
using AutoMapper.QueryableExtensions;
using EventTicketAPI.Data;
using EventTicketAPI.DTOs;
using EventTicketAPI.Enums;
using EventTicketAPI.Entities;
using EventTicketAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventTicketAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly EventTicketAPIDbContext _context;
        private readonly IMapper _mapper;
        
        public BookingService(EventTicketAPIDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BookingDto?> CreateBookingAsync(CreateBookingDto bookingDto, string userId)
        {
            var eventToBook = await _context.Events.FindAsync(bookingDto.EventId);

            if(eventToBook == null || eventToBook.AvailableTickets < bookingDto.NumberOfTickets)
            {
                return null;
            }

            var booking = new Booking
            {
                EventId = bookingDto.EventId,
                UserId = userId,
                NumberOfTickets = bookingDto.NumberOfTickets,
                TotalPrice = eventToBook.Price * bookingDto.NumberOfTickets,
                BookingData = DateTime.UtcNow,
                Status = BookingStatus.Confirmed
            };

            eventToBook.AvailableTickets -= bookingDto.NumberOfTickets;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return await GetBookingByIdAsync(booking.Id, userId);
        }

         public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(string userId)
         {
            return await _context.Bookings
                .Where(b => b.UserId == userId)
                .ProjectTo<BookingDto>(_mapper.ConfigurationProvider) //dto'ya çevirdik
                .ToListAsync();
         }

        public async Task<BookingDto?> GetBookingByIdAsync(int bookingId, string userId)
        {
            return await _context.Bookings
                .Where(b => b.Id == bookingId && b.UserId == userId)
                .ProjectTo<BookingDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
    }
}
