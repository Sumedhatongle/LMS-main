using Microsoft.EntityFrameworkCore;
using MedicalDashboard.API.Data;
using MedicalDashboard.API.Models;
using MedicalDashboard.API.DTOs;
using System.Security.Cryptography;
using System.Text;

namespace MedicalDashboard.API.Services
{
    public interface IAuthService
    {
        Task<UserResponse?> SignUpAsync(SignUpRequest request);
        Task<UserResponse?> LoginAsync(LoginRequest request);
        Task<UserResponse?> UpdateProfileAsync(int userId, UpdateProfileRequest request);
        Task<User?> GetUserByIdAsync(int userId);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserResponse?> SignUpAsync(SignUpRequest request)
        {
            // Check if user already exists
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return null;
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = HashPassword(request.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return MapToUserResponse(user);
        }

        public async Task<UserResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            
            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                return null;
            }

            return MapToUserResponse(user);
        }

        public async Task<UserResponse?> UpdateProfileAsync(int userId, UpdateProfileRequest request)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            user.FullName = request.FullName;
            user.Email = request.Email;
            user.Gender = request.Gender;
            user.PhoneNumber = request.PhoneNumber;

            await _context.SaveChangesAsync();
            return MapToUserResponse(user);
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        private UserResponse MapToUserResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Gender = user.Gender,
                PhoneNumber = user.PhoneNumber,
                ProfileImage = user.ProfileImage
            };
        }
    }
}