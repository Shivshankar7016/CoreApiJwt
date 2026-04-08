using JwtApiNetCore.Api.Models;
using JwtApiNetCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace JwtApiNetCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwtTokenService;
        public AuthController(IJwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
        }
        [HttpPost("Login")]
        public IActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = _jwtTokenService.GenerateToken(request);
            if (token is null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(token);
        }
    }
}
