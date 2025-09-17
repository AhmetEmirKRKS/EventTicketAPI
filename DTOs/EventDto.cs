using EventTicketAPI.Enums;

namespace EventTicketAPI.DTOs
{
    public class EventDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public int AvailableTickets { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}
