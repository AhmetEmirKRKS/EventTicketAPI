using EventTicketAPI.DTOs;

namespace EventTicketAPI.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllEventsAsync();
        Task<EventDto?> GetEventByIdAsync(int id);
        Task<EventDto> CreateEventAsync(CreateEventDto createEventDto);
        Task<bool> UpdateEventAsync(int id, CreateEventDto updateEventDto);
        Task<bool> DeleteEventAsync(int id);
    }
}
