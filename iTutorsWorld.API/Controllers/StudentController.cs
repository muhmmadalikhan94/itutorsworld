using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iTutorsWorld.API.Data;
using System.Security.Claims;

namespace iTutorsWorld.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "student")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        
        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        
        [HttpGet("timetable")]
        public async Task<IActionResult> GetTimetable()
        {
            var userId = GetUserId();
            var timetable = await _context.Timetables
                .Where(t => t.StudentId == userId)
                .ToListAsync();
            return Ok(timetable);
        }
        
        [HttpGet("marks")]
        public async Task<IActionResult> GetMarks()
        {
            var userId = GetUserId();
            var marks = await _context.Marks
                .Where(m => m.StudentId == userId)
                .ToListAsync();
            return Ok(marks);
        }
        
        [HttpGet("homework")]
        public async Task<IActionResult> GetHomework()
        {
            var userId = GetUserId();
            var homework = await _context.Homework
                .Where(h => h.StudentId == userId)
                .ToListAsync();
            return Ok(homework);
        }
        
        [HttpGet("teachers")]
        public async Task<IActionResult> GetTeachers()
        {
            var teachers = await _context.Users
                .Where(u => u.Role == "teacher" && u.IsApproved == true)
                .Select(u => new {
                    u.Id,
                    u.Name,
                    u.Subject,
                    u.Experience,
                    u.HourlyRate,
                    u.Rating,
                    u.Level
                })
                .ToListAsync();
            return Ok(teachers);
        }
    }
}