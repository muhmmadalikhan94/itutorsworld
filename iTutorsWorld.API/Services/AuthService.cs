using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using iTutorsWorld.API.Data;
using iTutorsWorld.API.DTOs;
using iTutorsWorld.API.Models;
using iTutorsWorld.API.Helpers;
using BCrypt.Net;

namespace iTutorsWorld.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;
        
        public AuthService(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }
        
        public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
        {
            // Check if email exists
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email) ||
                await _context.TeacherRequests.AnyAsync(t => t.Email == dto.Email))
            {
                throw new Exception("Email already registered");
            }
            
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            
            // If teacher, create request for approval
            if (dto.Role == "teacher")
            {
                var teacherRequest = new TeacherRequest
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    PasswordHash = passwordHash,
                    Subject = dto.Subject,
                    Experience = dto.Experience,
                    HourlyRate = dto.HourlyRate ?? 0,
                    CVFileName = dto.CVFileName,
                    Level = dto.Level,
                    Status = "Pending"
                };
                
                _context.TeacherRequests.Add(teacherRequest);
                await _context.SaveChangesAsync();
                
                return new UserResponseDto
                {
                    Id = teacherRequest.Id,
                    Name = teacherRequest.Name,
                    Email = teacherRequest.Email,
                    Role = "teacher",
                    IsApproved = false
                };
            }
            
            // Create user (student or admin)
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role,
                Level = dto.Level,
                FeeStatus = dto.Role == "student" ? "pending" : null,
                FeeDue = dto.Role == "student" ? 15000 : null,
                TotalFee = dto.Role == "student" ? 15000 : null
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            var token = _jwtHelper.GenerateToken(user);
            
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Level = user.Level,
                FeeStatus = user.FeeStatus,
                FeeDue = user.FeeDue,
                Token = token
            };
        }
        
        public async Task<UserResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid credentials");
            }
            
            if (user.Role == "teacher" && user.IsApproved != true)
            {
                throw new Exception("Teacher account not yet approved");
            }
            
            var token = _jwtHelper.GenerateToken(user);
            
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Level = user.Level,
                Subject = user.Subject,
                FeeStatus = user.FeeStatus,
                FeeDue = user.FeeDue,
                IsApproved = user.IsApproved,
                Token = token
            };
        }
    }
}