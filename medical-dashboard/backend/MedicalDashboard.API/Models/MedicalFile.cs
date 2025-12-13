using System.ComponentModel.DataAnnotations;

namespace MedicalDashboard.API.Models
{
    public class MedicalFile
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string FileType { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}