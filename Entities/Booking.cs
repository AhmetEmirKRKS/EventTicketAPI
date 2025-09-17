using EventTicketAPI.Enums;

namespace EventTicketAPI.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime BookingData { get; set; }
        public int NumberOfTickets { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; } //enum'u burada kullanıcaz

        //Event ile ilişkili olanlar (foreign key)
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        //User ile ilişki (foreign key)
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;
    }
}
