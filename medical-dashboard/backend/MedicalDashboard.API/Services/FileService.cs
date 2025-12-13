using Microsoft.EntityFrameworkCore;
using MedicalDashboard.API.Data;
using MedicalDashboard.API.Models;
using MedicalDashboard.API.DTOs;

namespace MedicalDashboard.API.Services
{
    public interface IFileService
    {
        Task<MedicalFileResponse?> UploadFileAsync(int userId, FileUploadRequest request);
        Task<List<MedicalFileResponse>> GetUserFilesAsync(int userId);
        Task<bool> DeleteFileAsync(int fileId, int userId);
        Task<(byte[] fileBytes, string contentType, string fileName)?> GetFileAsync(string filePath);
    }

    public class FileService : IFileService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _uploadsPath;

        public FileService(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _uploadsPath = Path.Combine(_environment.ContentRootPath, "uploads");
            
            if (!Directory.Exists(_uploadsPath))
            {
                Directory.CreateDirectory(_uploadsPath);
            }
        }

        public async Task<MedicalFileResponse?> UploadFileAsync(int userId, FileUploadRequest request)
        {
            try
            {
                // Validate file type
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return null;
                }

                // Generate unique filename
                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(_uploadsPath, uniqueFileName);

                // Save file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.File.CopyToAsync(stream);
                }

                // Save file info to database
                var medicalFile = new MedicalFile
                {
                    FileName = request.FileName,
                    FileType = request.FileType,
                    FilePath = uniqueFileName,
                    UserId = userId
                };

                _context.MedicalFiles.Add(medicalFile);
                await _context.SaveChangesAsync();

                return MapToFileResponse(medicalFile);
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<MedicalFileResponse>> GetUserFilesAsync(int userId)
        {
            var files = await _context.MedicalFiles
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.UploadDate)
                .ToListAsync();

            return files.Select(MapToFileResponse).ToList();
        }

        public async Task<bool> DeleteFileAsync(int fileId, int userId)
        {
            var file = await _context.MedicalFiles
                .FirstOrDefaultAsync(f => f.Id == fileId && f.UserId == userId);

            if (file == null) return false;

            try
            {
                // Delete physical file
                var filePath = Path.Combine(_uploadsPath, file.FilePath);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                // Delete from database
                _context.MedicalFiles.Remove(file);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(byte[] fileBytes, string contentType, string fileName)?> GetFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_uploadsPath, filePath);
                if (!File.Exists(fullPath)) return null;

                var fileBytes = await File.ReadAllBytesAsync(fullPath);
                var contentType = GetContentType(Path.GetExtension(filePath));
                
                return (fileBytes, contentType, filePath);
            }
            catch
            {
                return null;
            }
        }

        private string GetContentType(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        private MedicalFileResponse MapToFileResponse(MedicalFile file)
        {
            return new MedicalFileResponse
            {
                Id = file.Id,
                FileName = file.FileName,
                FileType = file.FileType,
                FilePath = file.FilePath,
                UploadDate = file.UploadDate,
                UserId = file.UserId
            };
        }
    }
}