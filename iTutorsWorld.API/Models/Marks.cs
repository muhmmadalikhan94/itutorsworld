using System;
using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.Models
{
    public class Marks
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
        public string TestName { get; set; }
        
        [Required]
        public int MarksObtained { get; set; }
        
        [Required]
        public int TotalMarks { get; set; }
        
        public DateTime TestDate { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}