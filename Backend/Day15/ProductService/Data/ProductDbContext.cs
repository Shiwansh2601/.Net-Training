using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{

    public class ProductDbContext : DbContext
  {
      // Parameterless constructor (useful for simple console apps or testing)
      public ProductDbContext()
      {
      }

      

      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      {
          if (!optionsBuilder.IsConfigured)
          {
              // CONFUSION POINT: Hardcoding Secrets
              // Never hardcode database credentials in source code for production.
              // Use environment variables, User Secrets, or Azure Key Vault.
              optionsBuilder.UseSqlServer("Server=tcp:shiwsql.database.windows.net,1433;Initial Catalog=shiwProduct;Persist Security Info=False;User ID=shiwadmin;Password=Shiw@123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
          }
      }

      // CONFUSION POINT 5: DbSet and Table Mapping
      // 'Products' is the name EF Core assigns to the SQL table by default.
      // Queries run against this DbSet are translated to SQL queries via LINQ.
      public DbSet<Product> Products { get; set; } = null!;
  }
}