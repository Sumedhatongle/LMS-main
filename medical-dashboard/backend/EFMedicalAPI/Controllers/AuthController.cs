using Microsoft.AspNetCore.Mvc;
using EFMedicalAPI.Data;
using EFMedicalAPI.Models;
using EFMedicalAPI.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EFMedicalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext context, ILogger<AuthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var userCount = _context.Users.Count();
            var users = _context.Users.Select(u => new { u.Id, u.Email, u.FullName }).ToList();
            return Ok(new { message = "Auth API is working", userCount, users, dbConnected = true });
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpRequest request)
        {
            try
            {
                _logger.LogInformation($"SignUp request received: {request.Email}, ProfilePicture length: {request.ProfilePicture?.Length ?? 0}");
                
                // Check if user already exists
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { error = "User with this email already exists" });
                }

                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Gender = request.Gender,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    ProfilePicture = request.ProfilePicture,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"User created with ProfilePicture: {!string.IsNullOrEmpty(user.ProfilePicture)}");
                
                return Ok(new { message = "User created successfully", user = new { user.Id, user.FullName, user.Email, user.Gender, user.PhoneNumber, user.ProfilePicture } });
            }
            catch (Exception ex)
            {
                _logger.LogError($"SignUp error: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation($"Login attempt for email: {request.Email}");
                
                var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
                
                if (user == null)
                {
                    _logger.LogWarning($"User not found for email: {request.Email}");
                    return Unauthorized(new { message = "Invalid email or password" });
                }
                
                _logger.LogInformation($"User found: {user.Email}, verifying password");
                
                if (BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    _logger.LogInformation($"Login successful for user: {user.Email}");
                    return Ok(new { message = "Login successful", user = new { user.Id, user.FullName, user.Email, user.Gender, user.PhoneNumber, user.ProfilePicture } });
                }
                
                _logger.LogWarning($"Password verification failed for user: {user.Email}");
                return Unauthorized(new { message = "Invalid email or password" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var user = await _context.Users.OrderByDescending(u => u.Id).FirstOrDefaultAsync();
                
                if (user != null)
                {
                    return Ok(new { 
                        message = "Profile data", 
                        user = new { 
                            user.Id, 
                            user.FullName, 
                            user.Email, 
                            user.Gender, 
                            user.PhoneNumber,
                            user.ProfilePicture
                        } 
                    });
                }
                
                return NotFound(new { message = "No user found. Please register first." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("profile/{id}")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] SignUpRequest request)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.FullName = request.FullName;
                user.Email = request.Email;
                user.Gender = request.Gender;
                user.PhoneNumber = request.PhoneNumber;
                if (!string.IsNullOrEmpty(request.ProfilePicture))
                {
                    user.ProfilePicture = request.ProfilePicture;
                }
                await _context.SaveChangesAsync();
                return Ok(new { message = "Profile updated successfully", user = new { user.Id, user.FullName, user.Email, user.Gender, user.PhoneNumber, user.ProfilePicture } });
            }
            return NotFound();
        }
    }
}