using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using iTutorsWorld.API.Data;

namespace iTutorsWorld.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("teachers")]
        public IActionResult Teachers()
        {
            return Ok(_db.Teachers.Select(t => new
            {
                t.Id,
                t.Approved,
                t.CvPath,
                Email = t.User.Email
            }));
        }

        [HttpPost("approve-teacher/{id}")]
        public IActionResult ApproveTeacher(int id)
        {
            var teacher = _db.Teachers.First(x => x.Id == id);
            teacher.Approved = true;

            var user = _db.Users.Find(teacher.UserId);
            user.IsApproved = true;

            _db.SaveChanges();
            return Ok();
        }
    }
}
