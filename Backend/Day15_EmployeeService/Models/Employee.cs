using System.ComponentModel.DataAnnotations;

namespace Day15_EmployeeService.Models
{
    public class Employee
    {
        [Key]
        public int EmpID { get; set; }

        public string EmpName { get; set; }

        public int DeptID { get; set; }

        public int Salary { get; set; }
    }
}
