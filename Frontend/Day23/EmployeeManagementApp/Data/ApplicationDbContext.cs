using EmployeeManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApp.Data
{
    /// <summary>
    /// Entity Framework Core Database Context.
    /// Acts as the bridge between your C# domain models (Employee, User) and SQL Server tables.
    /// EF Core handles SQL query generation, connection management, and change tracking.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        // Constructor that accepts DbContextOptions and passes them to the base DbContext class.
        // This is where the SQL Server connection string configured in Program.cs is injected.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet represents the collection of all entities in the context that can be queried from the database.
        // Maps to the "Employees" table in SQL Server.
        public DbSet<Employee> Employees { get; set; }

        // Maps to the "Users" table in SQL Server for Authentication & Authorization.
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Fluent API configuration for fine-tuning database schema, constraints, and relationships.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee entity
            modelBuilder.Entity<Employee>(entity =>
            {
                // Ensure unique email addresses for employees
                entity.HasIndex(e => e.Email)
                      .IsUnique();

                // Explicitly define decimal precision for Salary (18 digits total, 2 decimal places)
                entity.Property(e => e.Salary)
                      .HasColumnType("decimal(18,2)");
            });

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                // Ensure unique email addresses for login
                entity.HasIndex(u => u.Email)
                      .IsUnique();
            });
        }
    }
}
