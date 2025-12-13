using Microsoft.AspNetCore.Mvc;

namespace MedicalDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetFiles()
        {
            return Ok(new object[] { });
        }

        [HttpPost("upload")]
        public IActionResult UploadFile([FromForm] IFormFile file, [FromForm] string fileType, [FromForm] string fileName)
        {
            return Ok(new { message = "File uploaded successfully", file = new { id = 1, fileName, fileType, filePath = "test.pdf", uploadDate = DateTime.Now } });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFile(int id)
        {
            return Ok(new { message = "File deleted successfully" });
        }
    }
}