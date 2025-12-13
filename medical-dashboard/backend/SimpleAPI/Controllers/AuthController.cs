using Microsoft.AspNetCore.Mvc;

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
        return Ok(new { message = "User created", user = new { id = 1, fullName = "Test User", email = "test@test.com" } });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] object request)
    {
        return Ok(new { message = "Login successful", user = new { id = 1, fullName = "Test User", email = "test@test.com" } });
    }
}