using System.ComponentModel.DataAnnotations;

namespace EventTicketAPI.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        [Range(1, 10, ErrorMessage = "Tek seferde en az 1, en fazla 10 bilet alabilirsiniz")]
        public int NumberOfTickets { get; set; }
    }
}
