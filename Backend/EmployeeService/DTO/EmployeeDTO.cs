using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeService.DTO
{
    public class EmployeeDTO
    {
        [Required]
        public int EmpID { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Employee name must be between 3 and 50 characters")]
        public string EmpName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department ID is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Department ID must be greater than 0")]
        public int DeptID { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Salary must be greater than 0")]
        public int Salary { get; set; }
    }
}