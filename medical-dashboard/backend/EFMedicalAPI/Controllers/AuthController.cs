using Microsoft.AspNetCore.Mvc;
using EFMedicalAPI.Data;
using EFMedicalAPI.Models;

namespace EFMedicalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var userCount = _context.Users.Count();
            return Ok(new { message = "Auth API is working", userCount, dbConnected = true });
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] object request)
        {
            var user = new User
            {
                FullName = "Test User",
                Email = "test@test.com",
                Gender = "Male",
                PhoneNumber = "1234567890",
                PasswordHash = "hashed"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User created successfully", user = new { user.Id, user.FullName, user.Email } });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] object request)
        {
            return Ok(new { message = "Login successful", user = new { id = 1, fullName = "Test User", email = "test@test.com" } });
        }

        [HttpGet]
        [Route("profile")]
        public IActionResult GetProfile()
        {
            var user = _context.Users.FirstOrDefault();
            if (user != null)
            {
                return Ok(new { message = "Profile data", user = new { user.Id, user.FullName, user.Email, user.Gender, user.PhoneNumber } });
            }
            
            // Create default user if none exists
            var defaultUser = new User
            {
                FullName = "Default User",
                Email = "default@test.com",
                Gender = "Male",
                PhoneNumber = "1234567890",
                PasswordHash = "hashed"
            };
            _context.Users.Add(defaultUser);
            _context.SaveChanges();
            
            return Ok(new { message = "Profile data", user = new { defaultUser.Id, defaultUser.FullName, defaultUser.Email, defaultUser.Gender, defaultUser.PhoneNumber } });
        }

        [HttpPut]
        [Route("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] object request)
        {
            var user = _context.Users.FirstOrDefault();
            if (user != null)
            {
                user.FullName = "Updated User";
                user.Email = "updated@test.com";
                await _context.SaveChangesAsync();
                return Ok(new { message = "Profile updated successfully", user = new { user.Id, user.FullName, user.Email } });
            }
            return NotFound();
        }
    }
}