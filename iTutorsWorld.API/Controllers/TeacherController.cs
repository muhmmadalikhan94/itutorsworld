using System;
using System.Linq;
using System.Security.Claims;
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
    [Authorize(Roles = "teacher")]
    public class TeacherController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public TeacherController(AppDbContext context)
        {
            _context = context;
        }
        
        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        
        [HttpGet("schedule")]
        public async Task<IActionResult> GetSchedule()
        {
            var userId = GetUserId();
            var schedule = await _context.Timetables
                .Where(t => t.TeacherId == userId)
                .ToListAsync();
            return Ok(schedule);
        }
        
        [HttpPost("marks")]
        public async Task<IActionResult> UploadMarks([FromBody] Marks marks)
        {
            marks.TeacherId = GetUserId();
            marks.UploadedAt = DateTime.UtcNow;
            
            _context.Marks.Add(marks);
            await _context.SaveChangesAsync();
            
            return Ok(marks);
        }
        
        [HttpPost("homework")]
        public async Task<IActionResult> AssignHomework([FromBody] Homework homework)
        {
            homework.TeacherId = GetUserId();
            homework.AssignedAt = DateTime.UtcNow;
            homework.Status = "Pending";
            
            _context.Homework.Add(homework);
            await _context.SaveChangesAsync();
            
            return Ok(homework);
        }
        
        [HttpGet("students")]
        public async Task<IActionResult> GetMyStudents()
        {
            var userId = GetUserId();
            var studentIds = await _context.Timetables
                .Where(t => t.TeacherId == userId)
                .Select(t => t.StudentId)
                .Distinct()
                .ToListAsync();
                
            var students = await _context.Users
                .Where(u => studentIds.Contains(u.Id))
                .Select(u => new {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Level
                })
                .ToListAsync();
                
            return Ok(students);
        }
    }
}