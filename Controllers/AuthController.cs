
using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly JwtService _jwtService;
        private readonly IWebHostEnvironment _environment;

        public AuthController(
            AuthService authService,
            JwtService jwtService,
            IWebHostEnvironment environment)
        {
            _authService = authService;
            _jwtService = jwtService;
            _environment = environment;
        }

        // Register API
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            var user = _authService.Register(request);

            if (user == null)
            {
                return Conflict("Email already exists.");
            }

            return Ok(new
            {
                message = "Registration successful",
                user.Id,
                user.Username,
                user.Email,
                user.Role
            });
        }

        // Login API
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _authService.Login(request);

            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                message = "Login successful",
                token,
                user.Id,
                user.Username,
                user.Email,
                user.Role
            });
        }

        // Temporary Admin Setup - Development Only
        [HttpPost("make-admin/{email}")]
        public IActionResult MakeAdmin(string email)
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            var success = _authService.MakeAdmin(email);

            if (!success)
            {
                return NotFound("User not found.");
            }

            return Ok("Admin role assigned successfully.");
        }
    }
}
