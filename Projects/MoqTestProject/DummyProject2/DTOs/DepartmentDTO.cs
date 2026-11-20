using System.ComponentModel.DataAnnotations;

namespace DummyProject.DTO
{
    public class DepartmentDTO
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Department name must be between 2 and 100 characters")]
        public string DepartmentName { get; set; } = null!;

        [Required(ErrorMessage = "Department location is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Department location must be between 2 and 100 characters")]
        public string DeptLocation { get; set; } = null!;
    }
}