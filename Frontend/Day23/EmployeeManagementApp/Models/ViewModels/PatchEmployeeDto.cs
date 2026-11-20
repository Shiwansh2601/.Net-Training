using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models.ViewModels
{
    /// <summary>
    /// DTO (Data Transfer Object) for PATCH operation.
    /// In RESTful API design & modern MVC, a PATCH request updates only partial properties
    /// of an existing entity rather than replacing the entire model (like PUT does).
    /// Here, we allow updating specific fields (e.g. Status, Department, Salary) via AJAX.
    /// </summary>
    public class PatchEmployeeDto
    {
        [Required(ErrorMessage = "Employee ID is required for patch update.")]
        public int Id { get; set; }

        // All other fields are nullable/optional because in a PATCH request,
        // only the fields provided by the client will be modified in the database.
        public string? Department { get; set; }

        public string? Designation { get; set; }

        [Range(10000, 1000000, ErrorMessage = "Salary must be between ₹10,000 and ₹1,000,000.")]
        public decimal? Salary { get; set; }

        public string? Status { get; set; } // "Active", "Inactive", "On Leave"
    }
}
