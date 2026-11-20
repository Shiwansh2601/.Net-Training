using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeService.Models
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