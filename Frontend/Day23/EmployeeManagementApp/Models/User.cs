using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementApp.Models
{
    /// <summary>
    /// Represents an authenticated User in the system.
    /// Supports Role-Based Access Control (Admin vs Standard User).
    /// </summary>
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Stores a cryptographic hash of the password rather than plain text.
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Role for Authorization (e.g. "Admin" or "User").
        // Admins can Perform CRUD + Patch + Delete.
        // Users can Read and view details.
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
