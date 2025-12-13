using Microsoft.AspNetCore.Mvc;

namespace MedicalDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Auth API is working" });
        }

        [HttpPost("signup")]
        public IActionResult SignUp([FromBody] object request)
        {
            return Ok(new { message = "User created successfully", user = new { id = 1, fullName = "Test User", email = "test@test.com" } });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] object request)
        {
            return Ok(new { message = "Login successful", user = new { id = 1, fullName = "Test User", email = "test@test.com" } });
        }

        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok(new { message = "Profile data", user = new { id = 1, fullName = "Test User", email = "test@test.com", gender = "Male", phoneNumber = "9876543210" } });
        }

        [HttpPut("profile")]
        public IActionResult UpdateProfile([FromBody] object request)
        {
            return Ok(new { message = "Profile updated successfully", user = new { id = 1, fullName = "Updated User", email = "updated@test.com" } });
        }
    }
}