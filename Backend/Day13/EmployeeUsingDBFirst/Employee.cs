using Microsoft.EntityFrameworkCore;              // Required Packages...
using Microsoft.EntityFrameworkCore.SqlServer;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EmployeeCrud
{
  // Models
  public class Employee
  {
    [Key]  // Now EmpID primary key .....hoga ,anotation..
    public int EmpID { get; set; }

    public string EmpName { get; set; } = string.Empty;

    public int? DeptID { get; set; }

    public decimal? Salary { get; set; }
  }

  // Class for connect to database and create tables.
  class EmployeeDbContext : DbContext  // DbContext class for connecting to databse and create tables.
  {
    public EmployeeDbContext()
    {

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // OnConfiguring function  is used for connecting database..
    {
      optionsBuilder.UseSqlServer("Server=tcp:shiwsql.database.windows.net,1433;Initial Catalog=shiwdbhcl;Persist Security Info=False;User ID=shiwadmin;Password=Shiw@123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"); // iske through azure me databse se connection hoga..
    }

    public DbSet<Employee> Employee { get; set; }   // class <Employee> ye tables me convert hoga (Model ka name hai issi C# language me hai)
                                                    // Employee --> DbSet ka object hai which refer to tables later on.Issi se Linq ka use krenge on Employee object of DbSet type ka.
                                  

  }


  public class UI
  {
    public static void Main()
    {
        EmployeeDbContext dbContext = new EmployeeDbContext();
        var employees=dbContext.Employee.ToList();
        foreach(Employee emp in employees)
      {
        Console.WriteLine(emp.EmpName);
      }
    }
  }

}