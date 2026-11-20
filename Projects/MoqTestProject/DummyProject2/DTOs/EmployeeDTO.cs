using System.ComponentModel.DataAnnotations;

namespace DummyProject.DTO
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; } = null!;

        public decimal? Salary { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}