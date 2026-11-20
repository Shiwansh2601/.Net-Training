using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementApp.Models
{
    /// <summary>
    /// Represents an Employee entity in the database.
    /// This is the "Model" in the MVC (Model-View-Controller) pattern.
    /// It encapsulates the data structure, validation rules, and business attributes.
    /// </summary>
    public class Employee
    {
        // [Key] tells EF Core that 'Id' is the Primary Key column.
        // [DatabaseGenerated] ensures SQL Server automatically increments this value (IDENTITY column).
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Employee ID")]
        public int Id { get; set; }

        // [Required] enforces that this field cannot be null or empty in forms and database.
        // [StringLength] sets max and min character bounds, generating HTML5 minlength & maxlength attributes.
        // [Display] controls the label text rendered by Razor tag helper <label asp-for="FullName">.
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        // [EmailAddress] validates standard email formatting both on client-side and server-side.
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Corporate Email")]
        public string Email { get; set; } = string.Empty;

        // [Phone] validates telephone format.
        // RegularExpression ensures a standard 10-digit mobile number.
        [Required(ErrorMessage = "Mobile number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        [Display(Name = "Mobile Number")]
        public string Mobile { get; set; } = string.Empty;

        // [Range] sets acceptable numeric boundaries (e.g., minimum legal working age to retirement).
        [Required(ErrorMessage = "Age is required.")]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65 years.")]
        [Display(Name = "Age")]
        public int Age { get; set; }

        // Department categorizes the employee (IT, CS, HR, Finance, Marketing, Operations).
        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public string Department { get; set; } = string.Empty;

        // Designation/Job Role of the employee.
        [Required(ErrorMessage = "Designation/Job Title is required.")]
        [StringLength(60, ErrorMessage = "Designation cannot exceed 60 characters.")]
        [Display(Name = "Designation")]
        public string Designation { get; set; } = string.Empty;

        // [Column(TypeName = "decimal(18,2)")] defines standard currency precision in SQL Server.
        // [DataType(DataType.Currency)] tells Razor views to format as currency.
        [Required(ErrorMessage = "Salary is required.")]
        [Range(10000, 1000000, ErrorMessage = "Salary must be between ₹10,000 and ₹1,000,000.")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Monthly Salary (₹)")]
        public decimal Salary { get; set; }

        // Status allows tracking whether employee is Active, Inactive, or On Leave.
        // Used prominently for our PATCH operation demonstration!
        [Required(ErrorMessage = "Status is required.")]
        [Display(Name = "Employment Status")]
        public string Status { get; set; } = "Active"; // Options: "Active", "Inactive", "On Leave"

        // [DataType(DataType.Date)] formats the date field as YYYY-MM-DD for HTML5 date pickers.
        [Required(ErrorMessage = "Joining Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Joining Date")]
        public DateTime JoiningDate { get; set; } = DateTime.Today;

        // Timestamp when record was created for auditing purposes.
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
