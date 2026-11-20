using System;
using System.Collections.Generic;
using EmployeeLibrary.Models;
using EmployeeLibrary.Operations;
using EmployeeLibrary.Services;

namespace EmployeeLibrary
{
    
    public class UI
    {
        // Reference to our operations interface following repository pattern
        private static readonly IEmployeeOperations _service = new EmployeeService();

        public static void Main(string[] args)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("    EMPLOYEE MANAGEMENT SYSTEM (REPOSITORY PATTERN) ");
            Console.WriteLine("=================================================");

            bool running = true;

            while (running)
            {
                PrintMenu();
                Console.Write("Enter your choice (0-8): ");
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllEmployees();
                        break;
                    case "2":
                        SearchEmployeeById();
                        break;
                    case "3":
                        AddNewEmployee();
                        break;
                    case "4":
                        UpdateExistingEmployee();
                        break;
                    case "5":
                        DeleteEmployee();
                        break;
                    case "6":
                        CalculateEmployeeBonus();
                        break;
                    case "7":
                        CalculateAnnualSalary();
                        break;
                    case "8":
                        FilterByDepartment();
                        break;
                    case "0":
                        Console.WriteLine("Exiting application. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter a number between 0 and 8.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress Enter to return to menu...");
                    Console.ReadLine();
                }
            }
        }

        // =========================================================================
        // UI HELPER METHODS FOR CRUD & EXTRA OPERATIONS
        // =========================================================================

        private static void PrintMenu()
        {
            Console.WriteLine("\n------------------- MAIN MENU -------------------");
            Console.WriteLine("1. View All Employees (READ)");
            Console.WriteLine("2. Find Employee by ID (READ)");
            Console.WriteLine("3. Add New Employee (CREATE)");
            Console.WriteLine("4. Update Employee (UPDATE)");
            Console.WriteLine("5. Delete Employee (DELETE)");
            Console.WriteLine("6. Calculate Employee Bonus (EXTRA)");
            Console.WriteLine("7. Calculate Annual Salary (EXTRA)");
            Console.WriteLine("8. Filter Employees by Department (EXTRA)");
            Console.WriteLine("0. Exit");
            Console.WriteLine("-------------------------------------------------");
        }

        // 1. READ: Display all
        private static void DisplayAllEmployees()
        {
            Console.WriteLine("--- All Employees ---");
            List<Employee> employees = _service.GetAllEmployees();

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }

            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }

            Console.WriteLine($"Total Employees: {_service.GetTotalEmployeeCount()}");
        }

        // 2. READ: Search by Id
        private static void SearchEmployeeById()
        {
            Console.Write("Enter Employee ID to search: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Employee? emp = _service.GetEmployeeById(id);
                if (emp != null)
                {
                    Console.WriteLine($"Found: {emp}");
                }
                else
                {
                    Console.WriteLine($"Employee with ID {id} not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }

        // 3. CREATE: Add new
        private static void AddNewEmployee()
        {
            Console.WriteLine("--- Add New Employee ---");
            Console.Write("Enter ID (integer): ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid Age.");
                return;
            }

            Console.Write("Enter Department: ");
            string dept = Console.ReadLine() ?? "";

            Console.Write("Enter Monthly Salary: ");
            if (!double.TryParse(Console.ReadLine(), out double salary))
            {
                Console.WriteLine("Invalid Salary.");
                return;
            }

            Employee newEmp = new Employee(id, name, age, dept, salary);
            bool success = _service.AddEmployee(newEmp);

            if (success)
            {
                Console.WriteLine($"Employee '{name}' added successfully!");
            }
            else
            {
                Console.WriteLine("Failed to add employee. (Check for duplicate ID or invalid data)");
            }
        }

        // 4. UPDATE: Modify existing
        private static void UpdateExistingEmployee()
        {
            Console.WriteLine("--- Update Employee ---");
            Console.Write("Enter Employee ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Employee? existing = _service.GetEmployeeById(id);
            if (existing == null)
            {
                Console.WriteLine($"Employee with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Current Details: {existing}");

            Console.Write("Enter New Name (leave blank to keep current): ");
            string? name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name))
            {
                existing.Name = name;
            }

            Console.Write("Enter New Age (0 to keep current): ");
            if (int.TryParse(Console.ReadLine(), out int age) && age > 0)
            {
                existing.Age = age;
            }

            Console.Write("Enter New Department (leave blank to keep current): ");
            string? dept = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dept))
            {
                existing.Department = dept;
            }

            Console.Write("Enter New Salary (0 to keep current): ");
            if (double.TryParse(Console.ReadLine(), out double salary) && salary > 0)
            {
                existing.Salary = salary;
            }

            bool updated = _service.UpdateEmployee(existing);
            if (updated)
            {
                Console.WriteLine("Employee updated successfully!");
            }
            else
            {
                Console.WriteLine("Failed to update employee.");
            }
        }

        // 5. DELETE: Remove
        private static void DeleteEmployee()
        {
            Console.WriteLine("--- Delete Employee ---");
            Console.Write("Enter Employee ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                bool deleted = _service.DeleteEmployee(id);
                if (deleted)
                {
                    Console.WriteLine($"Employee with ID {id} deleted successfully.");
                }
                else
                {
                    Console.WriteLine($"Employee with ID {id} not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID.");
            }
        }

        // 6. EXTRA: Calculate Bonus
        private static void CalculateEmployeeBonus()
        {
            Console.WriteLine("--- Calculate Bonus ---");
            Console.Write("Enter Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter Performance Rating (1.0 to 5.0): ");
            if (!double.TryParse(Console.ReadLine(), out double rating))
            {
                Console.WriteLine("Invalid Rating.");
                return;
            }

            try
            {
                double bonus = _service.CalculateBonus(id, rating);
                Console.WriteLine($"Calculated Bonus for Employee {id} (Rating {rating}): ${bonus:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating bonus: {ex.Message}");
            }
        }

        // 7. EXTRA: Calculate Annual Salary
        private static void CalculateAnnualSalary()
        {
            Console.WriteLine("--- Calculate Annual Salary ---");
            Console.Write("Enter Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            try
            {
                double annualSalary = _service.CalculateAnnualSalary(id);
                Console.WriteLine($"Annual Salary for Employee {id}: ${annualSalary:F2} (Monthly * 12)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // 8. EXTRA: Filter by Department
        private static void FilterByDepartment()
        {
            Console.WriteLine("--- Filter Employees By Department ---");
            Console.Write("Enter Department Name (e.g., IT, HR, Finance): ");
            string dept = Console.ReadLine() ?? "";

            List<Employee> results = _service.GetEmployeesByDepartment(dept);
            if (results.Count == 0)
            {
                Console.WriteLine($"No employees found in '{dept}' department.");
                return;
            }

            Console.WriteLine($"Employees in {dept}:");
            foreach (var emp in results)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
