using AutoMapper;
using EventTicketAPI.Data;
using EventTicketAPI.DTOs;
using EventTicketAPI.Entities;
using EventTicketAPI.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace EventTicketAPI.Services
{
    public class EventService : IEventService
    {
        private readonly EventTicketAPIDbContext _context;
        private readonly IMapper _mapper;

        public EventService(EventTicketAPIDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<EventDto> CreateEventAsync(CreateEventDto createEventDto)
        {
            var newEvent = _mapper.Map<Event>(createEventDto);

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return _mapper.Map<EventDto>(newEvent);
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var eventToDelete = await _context.Events.FindAsync(id);
            if (eventToDelete == null) return false;

            _context.Events.Remove(eventToDelete);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<EventDto>> GetAllEventsAsync()
        {
            var events = await _context.Events.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<EventDto>>(events);
        }

        public async Task<EventDto?> GetEventByIdAsync(int id)
        {
            var eventEntity = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            return _mapper.Map<EventDto?>(eventEntity);
        }

        public async Task<bool> UpdateEventAsync(int id, CreateEventDto updateEventDto)
        {
            var eventToUpdate = await _context.Events.FindAsync(id);
            if (eventToUpdate == null) return false;

            _mapper.Map(updateEventDto, eventToUpdate);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
