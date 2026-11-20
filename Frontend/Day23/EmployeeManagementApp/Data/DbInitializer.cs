using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Data
{
    /// <summary>
    /// Helper class to ensure the SQL Server database is created and seeded with initial demo data.
    /// Runs at application startup in Program.cs.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // EnsureCreated() creates the database and all tables if they do not exist.
            // This allows the application to run immediately without running manual migrations!
            context.Database.EnsureCreated();

            // 1. Seed Users (if none exist)
            if (!context.Users.Any())
            {
                var users = new[]
                {
                    new User
                    {
                        FullName = "System Administrator",
                        Email = "admin@company.com",
                        PasswordHash = HashPassword("Admin@123"),
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        FullName = "Jane Staff",
                        Email = "user@company.com",
                        PasswordHash = HashPassword("User@123"),
                        Role = "User",
                        CreatedAt = DateTime.UtcNow
                    }
                };

                context.Users.AddRange(users);
                context.SaveChanges();
            }

            // 2. Seed Employees (if none exist)
            if (!context.Employees.Any())
            {
                var employees = new[]
                {
                    new Employee
                    {
                        FullName = "Aarav Sharma",
                        Email = "aarav.sharma@company.com",
                        Mobile = "9876543210",
                        Age = 28,
                        Department = "IT",
                        Designation = "Senior Full-Stack Developer",
                        Salary = 85000.00m,
                        Status = "Active",
                        JoiningDate = DateTime.Today.AddMonths(-18),
                        CreatedAt = DateTime.UtcNow
                    },
                    new Employee
                    {
                        FullName = "Priya Patel",
                        Email = "priya.patel@company.com",
                        Mobile = "9812345678",
                        Age = 25,
                        Department = "CS",
                        Designation = "Software Engineer",
                        Salary = 65000.00m,
                        Status = "Active",
                        JoiningDate = DateTime.Today.AddMonths(-8),
                        CreatedAt = DateTime.UtcNow
                    },
                    new Employee
                    {
                        FullName = "Rohan Verma",
                        Email = "rohan.verma@company.com",
                        Mobile = "9123456780",
                        Age = 34,
                        Department = "HR",
                        Designation = "HR Manager",
                        Salary = 75000.00m,
                        Status = "Active",
                        JoiningDate = DateTime.Today.AddYears(-3),
                        CreatedAt = DateTime.UtcNow
                    },
                    new Employee
                    {
                        FullName = "Ananya Iyer",
                        Email = "ananya.iyer@company.com",
                        Mobile = "9988776655",
                        Age = 31,
                        Department = "Finance",
                        Designation = "Senior Financial Analyst",
                        Salary = 92000.00m,
                        Status = "On Leave",
                        JoiningDate = DateTime.Today.AddYears(-2),
                        CreatedAt = DateTime.UtcNow
                    },
                    new Employee
                    {
                        FullName = "Vikram Singh",
                        Email = "vikram.singh@company.com",
                        Mobile = "9765432109",
                        Age = 29,
                        Department = "IT",
                        Designation = "DevOps Engineer",
                        Salary = 80000.00m,
                        Status = "Inactive",
                        JoiningDate = DateTime.Today.AddMonths(-14),
                        CreatedAt = DateTime.UtcNow
                    }
                };

                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }

        /// <summary>
        /// Computes SHA-256 hash of a password string for secure storage and comparison.
        /// In production enterprise systems, use ASP.NET Core PasswordHasher or BCrypt/Argon2.
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Verifies whether the provided plain password matches the stored hash.
        /// </summary>
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            var hashOfEntered = HashPassword(enteredPassword);
            return string.Equals(hashOfEntered, storedHash, StringComparison.Ordinal);
        }
    }
}
