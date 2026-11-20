using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EmployeeMVC.Models
{
    public class Employee
    {
    [Key]
    public int EmpID { get; set; }
    public string EmpName { get; set; }
    public decimal Salary { get; set; }
   

    public Employee(int empID, string empName, decimal salary)
    {
        EmpID = empID;
        EmpName = empName;
        Salary = salary;
    }
    public Employee()
    {
       
    }
    }
}