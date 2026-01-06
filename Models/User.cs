using System;
using System.ComponentModel.DataAnnotations;

namespace AdornersERP.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(150)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(150)]
        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public bool IsStaff { get; set; } = false;
        public bool IsSuperuser { get; set; } = false;

        public DateTime DateJoined { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }

        // Role can be a simple string or enum for now, or a separate table if RBAC gets complex.
        // For simple RBAC as requested (Admin vs User Hierarchy):
        public string Role { get; set; } = "User"; 
    }
}
