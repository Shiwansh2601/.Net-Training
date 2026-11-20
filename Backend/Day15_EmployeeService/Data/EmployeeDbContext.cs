using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;

namespace Day15_EmployeeService.Data
{
    public class EmployeeDbContext : DbContext
    {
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
                "Server=tcp:shiwsql.database.windows.net,1433;Initial Catalog=shiwProduct;Persist Security Info=False;User ID=shiwadmin;Password=Shiw@123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");


            }
        }

        public DbSet<Models.Employee> employees { get; set; }
    }
}
