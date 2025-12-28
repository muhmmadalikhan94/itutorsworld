using System;
using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.Models
{
    public class Timetable
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        public string Subject { get; set; }
        
        [Required]
        public string Day { get; set; } // Monday, Tuesday, etc.
        
        [Required]
        public string Time { get; set; } // 10:00 AM
        
        [Required]
        public string Duration { get; set; } // 1 hour
        
        public string Type { get; set; } // Online, In-Person
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}