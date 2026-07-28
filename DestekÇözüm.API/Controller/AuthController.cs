using DestekCozum.API.API.BusinessLayer.DTO.Auth;
using DestekCozum.API.API.BusinessLayer.Services.AuthServices;
using Microsoft.AspNetCore.Mvc;

namespace DestekCozum.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController:ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _authService.RegisterAsync(registerDto);

            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { message = "Kullanıcı başarıyla kaydedildi." });

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var authResponse = await _authService.LoginAsync(loginDto);

            if (authResponse == null)
                return Unauthorized(new { message = "E-posta adresi veya şifre hatalı." });

            return Ok(authResponse);
        }
    }
}
