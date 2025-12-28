using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iTutorsWorld.API.Data;
using iTutorsWorld.API.Models;

namespace iTutorsWorld.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public AdminController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpGet("teacher-requests")]
        public async Task<IActionResult> GetTeacherRequests()
        {
            var requests = await _context.TeacherRequests
                .Where(t => t.Status == "Pending")
                .ToListAsync();
            return Ok(requests);
        }
        
        [HttpPost("approve-teacher/{id}")]
        public async Task<IActionResult> ApproveTeacher(int id)
        {
            var request = await _context.TeacherRequests.FindAsync(id);
            if (request == null)
                return NotFound();
                
            var teacher = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = request.PasswordHash,
                Role = "teacher",
                Subject = request.Subject,
                Experience = request.Experience,
                HourlyRate = request.HourlyRate,
                Level = request.Level,
                IsApproved = true,
                CVFileName = request.CVFileName,
                Rating = 5.0
            };
            
            _context.Users.Add(teacher);
            request.Status = "Approved";
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Teacher approved successfully" });
        }
        
        [HttpPost("reject-teacher/{id}")]
        public async Task<IActionResult> RejectTeacher(int id)
        {
            var request = await _context.TeacherRequests.FindAsync(id);
            if (request == null)
                return NotFound();
                
            request.Status = "Rejected";
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Teacher request rejected" });
        }
        
        [HttpGet("students")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Users
                .Where(u => u.Role == "student")
                .Select(u => new {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Level,
                    u.FeeStatus,
                    u.FeeDue,
                    u.TotalFee,
                    u.CreatedAt
                })
                .ToListAsync();
            return Ok(students);
        }
        
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var totalStudents = await _context.Users.CountAsync(u => u.Role == "student");
            var totalTeachers = await _context.Users.CountAsync(u => u.Role == "teacher");
            var pendingTeachers = await _context.TeacherRequests.CountAsync(t => t.Status == "Pending");
            var totalFees = await _context.Users
                .Where(u => u.Role == "student" && u.FeeStatus == "paid")
                .SumAsync(u => u.TotalFee ?? 0);
                
            return Ok(new {
                totalStudents,
                totalTeachers,
                pendingTeachers,
                totalFees
            });
        }
    }
}