using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        
        [Required]
        public string Role { get; set; } // student, teacher, admin
        
        // Student fields
        public string? Level { get; set; }
        
        // Teacher fields
        public string? Subject { get; set; }
        public string? Experience { get; set; }
        public decimal? HourlyRate { get; set; }
        public string? CVFileName { get; set; }
    }
}