using EventTicketAPI.DTOs;
using Microsoft.AspNetCore.Identity;

namespace EventTicketAPI.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto);

        Task<string?> LoginUserAsync(LoginDto loginDto);
    }
}
