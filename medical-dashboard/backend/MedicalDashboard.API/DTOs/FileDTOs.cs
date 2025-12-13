using System.ComponentModel.DataAnnotations;

namespace MedicalDashboard.API.DTOs
{
    public class FileUploadRequest
    {
        [Required]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        public string FileType { get; set; } = string.Empty;
        
        [Required]
        public IFormFile File { get; set; } = null!;
    }

    public class MedicalFileResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadDate { get; set; }
        public int UserId { get; set; }
    }
}