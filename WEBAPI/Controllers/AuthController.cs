using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WBAPI.Auth;
using WBAPI.DTOs;

namespace WBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;

        public AuthController(TokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            if (dto.Username != "admin" || dto.Password != "Admin123*")
                return Unauthorized(new { message = "Credenciales inválidas" });

            var token = _tokenService.CreateToken(dto.Username);

            return Ok(new { token });
        }
    }
}