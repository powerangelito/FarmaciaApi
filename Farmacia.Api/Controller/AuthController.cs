using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Farmacia.Application.DTOs;
using Farmacia.Application.Interfaces;

namespace Farmacia.Api.Controller
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var response = await _authService.LoginAsync(loginDto);
            if (response == null) return Unauthorized("Credenciales incorrectas");

            return Ok(response);
        }
    }
}