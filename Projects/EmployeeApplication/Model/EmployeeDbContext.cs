using Microsoft.EntityFrameworkCore;

namespace EmployeeApplication.Model
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeePassport> EmployeePassports { get; set; }
    }
}
