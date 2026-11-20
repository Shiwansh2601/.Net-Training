using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EmployeeMGMTUsingDBFirst.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string JobTitle { get; set; } = null!;

    public decimal Salary { get; set; }

    public DateOnly HireDate { get; set; }

    public int DepartmentId { get; set; }

    [JsonIgnore] // <--- Breaks the cycle    
    public virtual Department Department { get; set; } = null!;  // one to one 
}
