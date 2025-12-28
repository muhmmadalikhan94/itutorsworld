using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using iTutorsWorld.API.Data;

namespace iTutorsWorld.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // GET ALL TEACHERS (Pending Approval)
    // =========================
    [HttpGet("teachers/pending")]
    public IActionResult GetPendingTeachers()
    {
        var teachers = _context.Teachers
            .Where(t => !t.IsApproved)
            .Select(t => new
            {
                t.Id,
                t.FullName,
                t.Email,
                t.CvPath
            })
            .ToList();

        return Ok(teachers);
    }

    // =========================
    // APPROVE TEACHER
    // =========================
    [HttpPost("teachers/approve/{id}")]
    public IActionResult ApproveTeacher(int id)
    {
        var teacher = _context.Teachers.FirstOrDefault(t => t.Id == id);

        if (teacher == null)
            return NotFound("Teacher not found");

        teacher.IsApproved = true;
        _context.SaveChanges();

        return Ok("Teacher approved successfully");
    }

    // =========================
    // GET ALL STUDENTS + FEE STATUS
    // =========================
    [HttpGet("students")]
    public IActionResult GetStudents()
    {
        var students = _context.Students
            .Select(s => new
            {
                s.Id,
                s.FullName,
                s.Email,
                s.FeeCleared
            })
            .ToList();

        return Ok(students);
    }

    // =========================
    // UPDATE STUDENT FEE STATUS
    // =========================
    [HttpPost("students/fee/{id}")]
    public IActionResult UpdateFeeStatus(int id, [FromQuery] bool cleared)
    {
        var student = _context.Students.FirstOrDefault(s => s.Id == id);

        if (student == null)
            return NotFound("Student not found");

        student.FeeCleared = cleared;
        _context.SaveChanges();

        return Ok("Fee status updated");
    }
}
