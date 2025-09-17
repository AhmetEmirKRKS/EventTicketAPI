using System.ComponentModel.DataAnnotations;

namespace EventTicketAPI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre Zorunludur")]
        public string Password { get; set; } = string.Empty;
    }
}
