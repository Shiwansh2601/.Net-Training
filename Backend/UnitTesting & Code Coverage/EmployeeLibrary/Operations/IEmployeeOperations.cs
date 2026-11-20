using System.Collections.Generic;
using EmployeeLibrary.Models;

namespace EmployeeLibrary.Operations
{
    
    public interface IEmployeeOperations
    {
       
        // BASIC CRUD OPERATIONS
       
        // 1. CREATE: Adds a new employee to the repository
        bool AddEmployee(Employee employee);

        // 2. READ: Retrieves all employees
        List<Employee> GetAllEmployees();

        // 2b. READ: Retrieves a single employee by their unique Id
        Employee? GetEmployeeById(int id);

        // 3. UPDATE: Updates an existing employee's details
        bool UpdateEmployee(Employee employee);

        // 4. DELETE: Removes an employee by their Id
        bool DeleteEmployee(int id);

        // =========================================================================
        // EXTRA BUSINESS FUNCTIONS
        // =========================================================================

        // Extra 1: Calculates bonus based on employee's salary and performance rating (1.0 to 5.0)
        double CalculateBonus(int employeeId, double performanceRating);

        // Extra 2: Calculates annual (yearly) salary (monthly salary * 12)
        double CalculateAnnualSalary(int employeeId);

        // Extra 3: Filters and retrieves all employees belonging to a specific department
        List<Employee> GetEmployeesByDepartment(string department);

        // Extra 4: Returns the total count of active employees
        int GetTotalEmployeeCount();
    }
}
