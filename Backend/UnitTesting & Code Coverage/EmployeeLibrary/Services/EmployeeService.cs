using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeLibrary.Models;
using EmployeeLibrary.Operations;

namespace EmployeeLibrary.Services
{
   
    public class EmployeeService : IEmployeeOperations
    {
        // In-memory list acting as our database repository
        private readonly List<Employee> _employees;

        /// <summary>
        /// Constructor: Initializes repository and seeds standard sample data.
        /// </summary>
        public EmployeeService()
        {
            _employees = new List<Employee>();

            // Seed initial sample employees so the application is ready to use immediately
            _employees.Add(new Employee(101, "Shiwansh", 22, "IT", 60000));
            _employees.Add(new Employee(102, "Shanu", 24, "HR", 50000));
            _employees.Add(new Employee(103, "Shreya", 26, "Finance", 70000));
        }

        // =========================================================================
        // CRUD OPERATION 1: CREATE (Add Employee)
        // =========================================================================
        /// <summary>
        /// Adds a new employee to the list.
        /// Validates that employee is not null, Id is positive, and Id is not a duplicate.
        /// </summary>
        public bool AddEmployee(Employee employee)
        {
            // Validation: Cannot add null object or invalid Id
            if (employee == null || employee.Id <= 0)
            {
                return false;
            }

            // Check if an employee with the same Id already exists
            Employee? existing = GetEmployeeById(employee.Id);
            if (existing != null)
            {
                // Duplicate Id not allowed
                return false;
            }

            // Add the valid employee to our collection
            _employees.Add(employee);
            return true;
        }

        // =========================================================================
        // CRUD OPERATION 2: READ (Get All & Get By Id)
        // =========================================================================
        /// <summary>
        /// Returns all employees currently in the repository.
        /// Returns a copy of the list to protect internal state.
        /// </summary>
        public List<Employee> GetAllEmployees()
        {
            return new List<Employee>(_employees);
        }

        /// <summary>
        /// Finds and returns an employee by their unique Id.
        /// Returns null if no matching employee is found.
        /// </summary>
        public Employee? GetEmployeeById(int id)
        {
            // Simple loop / LINQ Find to search by Id
            return _employees.Find(emp => emp.Id == id);
        }

        // =========================================================================
        // CRUD OPERATION 3: UPDATE (Update Employee)
        // =========================================================================
        /// <summary>
        /// Updates the details of an existing employee.
        /// Returns true if updated successfully, or false if employee not found.
        /// </summary>
        public bool UpdateEmployee(Employee employee)
        {
            if (employee == null)
            {
                return false;
            }

            // Locate existing record
            Employee? existing = GetEmployeeById(employee.Id);
            if (existing == null)
            {
                return false; // Employee not found
            }

            // Update employee properties
            existing.Name = employee.Name;
            existing.Age = employee.Age;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;

            return true;
        }

        // =========================================================================
        // CRUD OPERATION 4: DELETE (Delete Employee)
        // =========================================================================
        /// <summary>
        /// Deletes an employee by their Id.
        /// Returns true if found and removed; false otherwise.
        /// </summary>
        public bool DeleteEmployee(int id)
        {
            Employee? existing = GetEmployeeById(id);
            if (existing == null)
            {
                return false; // Nothing to delete
            }

            // Remove from collection
            return _employees.Remove(existing);
        }

        // =========================================================================
        // EXTRA FUNCTION 1: Calculate Bonus
        // =========================================================================
        /// <summary>
        /// Calculates performance bonus for an employee based on rating (1.0 - 5.0):
        /// - Rating >= 4.5 => 20% of salary
        /// - Rating >= 3.0 => 10% of salary
        /// - Rating < 3.0  => 5% of salary
        /// </summary>
        public double CalculateBonus(int employeeId, double performanceRating)
        {
            // Validate rating boundary
            if (performanceRating < 1.0 || performanceRating > 5.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(performanceRating),
                    "Performance rating must be between 1.0 and 5.0.");
            }

            // Find employee
            Employee? emp = GetEmployeeById(employeeId);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with ID {employeeId} does not exist.");
            }

            // Apply straightforward bonus percentage rules
            if (performanceRating >= 4.5)
            {
                return emp.Salary * 0.20; // 20% bonus
            }
            else if (performanceRating >= 3.0)
            {
                return emp.Salary * 0.10; // 10% bonus
            }
            else
            {
                return emp.Salary * 0.05; // 5% bonus
            }
        }

        // =========================================================================
        // EXTRA FUNCTION 2: Calculate Annual Salary
        // =========================================================================
        /// <summary>
        /// Calculates the annual (12-month) salary of the specified employee.
        /// </summary>
        public double CalculateAnnualSalary(int employeeId)
        {
            Employee? emp = GetEmployeeById(employeeId);
            if (emp == null)
            {
                throw new ArgumentException($"Employee with ID {employeeId} does not exist.");
            }

            // Monthly salary * 12 months
            return emp.Salary * 12;
        }

        // =========================================================================
        // EXTRA FUNCTION 3: Get Employees By Department
        // =========================================================================
        /// <summary>
        /// Filters and returns all employees working in a given department (case-insensitive).
        /// </summary>
        public List<Employee> GetEmployeesByDepartment(string department)
        {
            if (string.IsNullOrWhiteSpace(department))
            {
                return new List<Employee>();
            }

            return _employees
                .Where(e => string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // =========================================================================
        // EXTRA FUNCTION 4: Total Count
        // =========================================================================
        /// <summary>
        /// Returns total count of registered employees.
        /// </summary>
        public int GetTotalEmployeeCount()
        {
            return _employees.Count;
        }
    }
}
