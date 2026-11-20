using System;
using System.Collections.Generic;

namespace EmployeeMGMTUsingDBFirst.Models;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string? Location { get; set; }

    public virtual List<Employee> Employees { get; set; } = new List<Employee>();  //One to many
}
