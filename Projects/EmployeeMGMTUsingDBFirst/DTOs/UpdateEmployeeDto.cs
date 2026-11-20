using System.ComponentModel.DataAnnotations;

namespace EmployeeMGMTUsingDBFirst.DTOs;

public class UpdateEmployeeDto
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "First name must be between 2 and 50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Last name must be between 2 and 50 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job title is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Job title must be between 2 and 100 characters.")]
    public string JobTitle { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999.99",
        ErrorMessage = "Salary must be between 0.01 and 99,999,999.99.")]
    public decimal Salary { get; set; }

    [Required(ErrorMessage = "Hire date is required.")]
    [CustomValidation(typeof(UpdateEmployeeDto), nameof(ValidateHireDate))]
    public DateOnly? HireDate { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a valid department.")]
    public int DepartmentId { get; set; }

    public static ValidationResult? ValidateHireDate(
        DateOnly? hireDate, ValidationContext context)
    {
        if (!hireDate.HasValue)
            return new ValidationResult("Hire date is required.");

        if (hireDate.Value > DateOnly.FromDateTime(DateTime.Today))
            return new ValidationResult("Hire date cannot be in the future.");

        return ValidationResult.Success;
    }
}