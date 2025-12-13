using Microsoft.AspNetCore.Mvc;

namespace EFMedicalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "EF API is working", timestamp = DateTime.Now });
        }
    }
}