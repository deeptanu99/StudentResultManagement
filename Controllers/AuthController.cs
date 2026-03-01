using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace StudentResultManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new User
            {
                Email = dto.Email,
                Role = dto.Role
            };

            var createdUser = await _auth.Register(user, dto.Password);

            return Ok(new
            {
                createdUser.Id,
                createdUser.Email,
                createdUser.Role,
                Message = "User registered successfully!"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _auth.Login(dto.Email, dto.Password);

            if (token == null)
                return Unauthorized("Incorrect email or password");

            return Ok(new { Token = token });
        }
    }

    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // Admin or Student
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}