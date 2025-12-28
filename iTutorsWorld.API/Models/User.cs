using System;
using System.ComponentModel.DataAnnotations;

namespace iTutorsWorld.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        public string Role { get; set; } // student, teacher, admin
        
        // Student-specific fields
        public string? Level { get; set; } // A-Level, O-Level
        public string? FeeStatus { get; set; } // paid, pending
        public decimal? FeeDue { get; set; }
        public decimal? TotalFee { get; set; }
        
        // Teacher-specific fields
        public string? Subject { get; set; }
        public string? Experience { get; set; }
        public decimal? HourlyRate { get; set; }
        public bool? IsApproved { get; set; }
        public string? CVFileName { get; set; }
        public double? Rating { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}