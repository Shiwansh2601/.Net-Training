using System.ComponentModel.DataAnnotations;

namespace EmployeeMGMTUsingDBFirst.DTOs;

public class UpdateDepartmentDto
{
    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Department name must be between 2 and 100 characters.")]
    public string DepartmentName { get; set; } = string.Empty;

    [StringLength(100,
        ErrorMessage = "Location cannot exceed 100 characters.")]
    public string? Location { get; set; }
}