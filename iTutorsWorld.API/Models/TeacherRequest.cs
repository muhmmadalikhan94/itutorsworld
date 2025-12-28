using System;
using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.Models
{
    public class TeacherRequest
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        public string Subject { get; set; }
        
        [Required]
        public string Experience { get; set; }
        
        [Required]
        public decimal HourlyRate { get; set; }
        
        [Required]
        public string CVFileName { get; set; }
        
        public string Level { get; set; }
        
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    }
}