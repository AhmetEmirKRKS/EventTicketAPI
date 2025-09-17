using EventTicketAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace EventTicketAPI.DTOs
{
    public class CreateEventDto
    {
        [Required(ErrorMessage = "Etkinlik adı zorunludur")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Etkinlik adı 3 ile 100 karakter arasında olmalıdır")]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Etkinlik mekanı zorunludur")]
        public string Location { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        [Range(0.01, 9999.99, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Bilet Sayısı negatif olamaz")]
        public int AvailableTickets { get; set; }

        public EventCategory Category { get; set; }
    }
}
