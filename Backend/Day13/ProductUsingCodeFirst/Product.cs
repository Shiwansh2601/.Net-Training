using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

// NOTE: 'using Microsoft.EntityFrameworkCore.SqlServer;' is generally not needed 
// as a namespace import. It is an extension package providing .UseSqlServer() 
// on DbContextOptionsBuilder.

namespace ProductCrud
{
    // ==========================================
    // 1. Entity Model
    // ==========================================
    public class Product
    {
        // CONFUSION POINT 1: [Key] Annotation
        // EF Core conventions automatically treat a property named 'Id' or '<ClassName>Id' 
        // (case-insensitive) as the Primary Key. [Key] is only strictly mandatory if 
        // your key property has a custom name like 'ProductCode' or 'SKU'.
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        
        public int? Price { get; set; }
    }

    // ==========================================
    // 2. Database Context
    // ==========================================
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

    // ==========================================
    // 3. Execution / UI
    // ==========================================
    public class UI
    {
        public static void Main()
        {
            // CONFUSION POINT 6: Resource Disposal ('using' statement)
            // DbContext manages an unmanaged underlying database connection.
            // Always wrap it in a 'using' statement or declaration to ensure 
            // the database connection closes promptly, avoiding connection leaks.
            using (var dbContext = new ProductDbContext())
            {
                // CONFUSION POINT 7: Deferred Execution vs. Immediate Execution
                // - dbContext.Products is an IQueryable<Product> (no SQL is executed yet).
                // - .ToList() triggers immediate execution of 'SELECT * FROM Products' in SQL.
                var products = dbContext.Products.ToList();

                foreach (var product in products)
                {
                    Console.WriteLine(product.Name);
                }
            }
        }
    }
}