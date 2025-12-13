using Microsoft.AspNetCore.Mvc;
using EFMedicalAPI.Data;
using EFMedicalAPI.Models;

namespace EFMedicalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FilesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetFiles()
        {
            var files = _context.MedicalFiles.Select(f => new { f.Id, f.FileName, f.FileType, f.FilePath, f.UploadDate }).ToList();
            return Ok(files);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string fileType, [FromForm] string fileName)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("No file uploaded");

                // Limit file size to 10MB
                if (file.Length > 10 * 1024 * 1024)
                    return BadRequest("File size exceeds 10MB limit");

                // Read file content as base64
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var fileContent = Convert.ToBase64String(memoryStream.ToArray());

                var medicalFile = new MedicalFile
                {
                    FileName = fileName ?? file.FileName,
                    FileType = fileType ?? file.ContentType,
                    FilePath = $"data:{file.ContentType};base64,{fileContent}",
                    UserId = 1
                };

                _context.MedicalFiles.Add(medicalFile);
                await _context.SaveChangesAsync();

                return Ok(new { message = "File uploaded successfully", file = new { medicalFile.Id, medicalFile.FileName, medicalFile.FileType, FilePath = "[Base64 Data]", medicalFile.UploadDate } });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error uploading file", error = ex.Message });
            }
        }

        [HttpGet("{id}/preview")]
        public IActionResult PreviewFile(int id)
        {
            var file = _context.MedicalFiles.Find(id);
            if (file == null)
                return NotFound();

            return Ok(new { file.Id, file.FileName, file.FileType, file.FilePath });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var file = _context.MedicalFiles.Find(id);
            if (file != null)
            {
                _context.MedicalFiles.Remove(file);
                await _context.SaveChangesAsync();
                return Ok(new { message = "File deleted successfully" });
            }
            return NotFound();
        }
    }
}