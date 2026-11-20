using System;
using System.Collections.Generic;

namespace DummyProject.Models;

public  class Department
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string DepartmentLocation { get; set; } = null!;

    public List<Employee>employees {get;set;}=new List<Employee>();  // One to Many Relationship
}
