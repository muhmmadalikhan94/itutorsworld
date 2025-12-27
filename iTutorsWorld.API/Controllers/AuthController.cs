using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.IO;
using BCrypt.Net;
using iTutorsWorld.API.Data;
using iTutorsWorld.API.Models;
using iTutorsWorld.API.DTOs;
using iTutorsWorld.API.Services;

namespace iTutorsWorld.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtService _jwt;

        public AuthController(AppDbContext db, JwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        // -------------------------
        // STUDENT REGISTRATION
        // -------------------------
        [HttpPost("register-student")]
        public IActionResult RegisterStudent([FromBody] RegisterStudentDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Student",
                IsApproved = true
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            var student = new Student
            {
                UserId = user.Id,
                FeeStatus = "Unpaid"
            };

            _db.Students.Add(student);
            _db.SaveChanges();

            var token = _jwt.Generate(user);

            return Ok(new
            {
                message = "Student registered successfully",
                token,
                role = user.Role
            });
        }

        // -------------------------
        // TEACHER REGISTRATION
        // -------------------------
        [HttpPost("register-teacher")]
        [Consumes("multipart/form-data")]
        public IActionResult RegisterTeacher([FromForm] RegisterTeacherDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            if (dto.Cv == null || dto.Cv.Length == 0)
                return BadRequest("CV is required");

            // Save CV
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}_{dto.Cv.FileName}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                dto.Cv.CopyTo(stream);
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Teacher",
                IsApproved = false
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            var teacher = new Teacher
            {
                UserId = user.Id,
                CvPath = filePath,
                Approved = false
            };

            _db.Teachers.Add(teacher);
            _db.SaveChanges();

            return Ok(new
            {
                message = "Teacher registered successfully. Await admin approval."
            });
        }

        // -------------------------
        // LOGIN
        // -------------------------
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password");

            if (!user.IsApproved)
                return StatusCode(StatusCodes.Status403Forbidden,
                    "Account not approved by admin");

            var token = _jwt.Generate(user);

            return Ok(new
            {
                token,
                role = user.Role,
                name = user.Name
            });
        }
    }
}
