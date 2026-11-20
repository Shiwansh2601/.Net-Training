using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Data;

  public class EmployeeDbContext : DbContext
  {
      // Parameterless constructor (useful for simple console apps or testing)
      public EmployeeDbContext()
      {
      }

      

      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      {
          if (!optionsBuilder.IsConfigured)
          {
              // CONFUSION POINT: Hardcoding Secrets
              // Never hardcode database credentials in source code for production.
              // Use environment variables, User Secrets, or Azure Key Vault.
             //DB first approach

              //optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=hcldb;Integrated Security=True;TrustServerCertificate=True;");

            
    optionsBuilder.UseSqlServer(
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=hcldb2;Integrated Security=True;TrustServerCertificate=True;");


          }
      }

      // CONFUSION POINT 5: DbSet and Table Mapping
      // 'Products' is the name EF Core assigns to the SQL table by default.
      // Queries run against this DbSet are translated to SQL queries via LINQ.
      public DbSet<Employee> employees { get; set; } = null!;
  }