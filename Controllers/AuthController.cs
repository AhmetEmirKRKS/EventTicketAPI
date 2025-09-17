using EventTicketAPI.DTOs;
using EventTicketAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _authService.RegisterUserAsync(registerDto);

            if(result.Succeeded)
            {
                return Ok(new { Message = "KUllanıcı başarıyla oluşturuldu" });
            }

            foreach(var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return BadRequest(ModelState);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = await _authService.LoginUserAsync(loginDto);

            if(token == null)
            {
                return Unauthorized(new { Message = "kullanıcı adı veya şifre hatalı" });
            }

            return Ok(new { Token = token , Message = "Giriş Başarılı tebrikler"});
        }
    }
}
