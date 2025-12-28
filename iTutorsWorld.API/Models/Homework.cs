using System;
using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.Models
{
    public class Homework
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
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        public DateTime DueDate { get; set; }
        
        public string Status { get; set; } = "Pending"; // Pending, Submitted, Graded
        
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}