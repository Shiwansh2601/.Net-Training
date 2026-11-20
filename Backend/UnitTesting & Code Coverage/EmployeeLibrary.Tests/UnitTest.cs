using System;
using System.Collections.Generic;
using EmployeeLibrary.Models;
using EmployeeLibrary.Operations;
using EmployeeLibrary.Services;
using Xunit;

namespace EmployeeLibrary.Tests
{
    /// <summary>
    /// Unit test suite for Employee CRUD operations and extra business functions.
    /// Follows the standard AAA Pattern (Arrange, Act, Assert) on every test.
    /// Demonstrates testing for Create, Read, Update, Delete, Calculations, and Exceptions.
    /// </summary>
    public class UnitTest
    {
        // =========================================================================
        // 1. CRUD: CREATE TESTS (AddEmployee)
        // =========================================================================

        [Fact]
        public void AddEmployee_ValidEmployee_ReturnsTrueAndAddsToList()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            Employee newEmp = new Employee(104, "Vikas", 28, "IT", 65000);
            int initialCount = service.GetTotalEmployeeCount();

            // Act
            bool result = service.AddEmployee(newEmp);
            int updatedCount = service.GetTotalEmployeeCount();
            Employee? fetched = service.GetEmployeeById(104);

            // Assert
            Assert.True(result, "Expected AddEmployee to return true for a valid new employee.");
            Assert.Equal(initialCount + 1, updatedCount);
            Assert.NotNull(fetched);
            Assert.Equal("Vikas", fetched.Name);
        }

        /// <summary>
        /// Negative Test: Adding an employee with an already existing ID should be rejected.
        /// Expected: Returns false and list size does not change.
        /// </summary>
        [Fact]
        public void AddEmployee_DuplicateId_ReturnsFalse()
        {
            // Arrange: 101 already exists in initial seeded data (Shiwansh)
            IEmployeeOperations service = new EmployeeService();
            Employee duplicateEmp = new Employee(101, "Duplicate Shiwansh", 30, "IT", 80000);
            int countBefore = service.GetTotalEmployeeCount();

            // Act
            bool result = service.AddEmployee(duplicateEmp);
            int countAfter = service.GetTotalEmployeeCount();

            // Assert
            Assert.False(result, "Expected AddEmployee to return false when duplicate Id is provided.");
            Assert.Equal(countBefore, countAfter);
        }

        /// <summary>
        /// Negative Test: Attempting to add a null employee.
        /// Expected: Returns false.
        /// </summary>
        [Fact]
        public void AddEmployee_NullEmployee_ReturnsFalse()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();

            // Act
            bool result = service.AddEmployee(null!);

            // Assert
            Assert.False(result, "Expected AddEmployee to return false when employee object is null.");
        }

        // =========================================================================
        // 2. CRUD: READ TESTS (GetAllEmployees & GetEmployeeById)
        // =========================================================================

        /// <summary>
        /// Tests retrieving all employees.
        /// Expected: Returns non-empty list containing the initial seeded records.
        /// </summary>
        [Fact]
        public void GetAllEmployees_ReturnsAllEmployees()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();

            // Act
            List<Employee> list = service.GetAllEmployees();

            // Assert
            Assert.NotNull(list);
            Assert.NotEmpty(list);
            Assert.True(list.Count >= 3, "Seeded list should contain at least 3 initial employees.");
        }

        /// <summary>
        /// Tests retrieving a single employee by valid Id.
        /// Expected: Returns the matching employee object with correct attributes.
        /// </summary>
        [Fact]
        public void GetEmployeeById_ExistingId_ReturnsMatchingEmployee()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int existingId = 101; // Seeded as "Shiwansh"

            // Act
            Employee? employee = service.GetEmployeeById(existingId);

            // Assert
            Assert.NotNull(employee);
            Assert.Equal(existingId, employee.Id);
            Assert.Equal("Shiwansh", employee.Name);
            Assert.Equal("IT", employee.Department);
        }

        /// <summary>
        /// Negative Test: Retrieving an employee with an Id that does not exist.
        /// Expected: Returns null.
        /// </summary>
        [Fact]
        public void GetEmployeeById_NonExistingId_ReturnsNull()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int nonExistingId = 999;

            // Act
            Employee? result = service.GetEmployeeById(nonExistingId);

            // Assert
            Assert.Null(result);
        }

        // =========================================================================
        // 3. CRUD: UPDATE TESTS (UpdateEmployee)
        // =========================================================================

        /// <summary>
        /// Tests updating an existing employee's information.
        /// Expected: Returns true and verifies updated field values.
        /// </summary>
        [Fact]
        public void UpdateEmployee_ExistingEmployee_UpdatesPropertiesAndReturnsTrue()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            Employee updatedDetails = new Employee(102, "Shanu Verma", 25, "Operations", 55000);

            // Act
            bool updateResult = service.UpdateEmployee(updatedDetails);
            Employee? fetched = service.GetEmployeeById(102);

            // Assert
            Assert.True(updateResult, "UpdateEmployee should return true for existing employee.");
            Assert.NotNull(fetched);
            Assert.Equal("Shanu Verma", fetched.Name);
            Assert.Equal(25, fetched.Age);
            Assert.Equal("Operations", fetched.Department);
            Assert.Equal(55000, fetched.Salary);
        }

        /// <summary>
        /// Negative Test: Attempting to update an employee who does not exist.
        /// Expected: Returns false.
        /// </summary>
        [Fact]
        public void UpdateEmployee_NonExistingEmployee_ReturnsFalse()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            Employee ghostEmployee = new Employee(888, "Ghost", 40, "None", 10000);

            // Act
            bool result = service.UpdateEmployee(ghostEmployee);

            // Assert
            Assert.False(result, "UpdateEmployee should return false when employee does not exist.");
        }

        // =========================================================================
        // 4. CRUD: DELETE TESTS (DeleteEmployee)
        // =========================================================================

        /// <summary>
        /// Tests deleting an existing employee.
        /// Expected: Returns true, removes the employee, and decreases total count.
        /// </summary>
        [Fact]
        public void DeleteEmployee_ExistingId_RemovesEmployeeAndReturnsTrue()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int targetId = 103; // Seeded as "Shreya"
            int countBefore = service.GetTotalEmployeeCount();

            // Act
            bool result = service.DeleteEmployee(targetId);
            int countAfter = service.GetTotalEmployeeCount();
            Employee? searchResult = service.GetEmployeeById(targetId);

            // Assert
            Assert.True(result, "DeleteEmployee should return true for existing employee.");
            Assert.Equal(countBefore - 1, countAfter);
            Assert.Null(searchResult); // Verify employee can no longer be retrieved
        }

        /// <summary>
        /// Negative Test: Attempting to delete an employee with non-existent ID.
        /// Expected: Returns false and count remains unchanged.
        /// </summary>
        [Fact]
        public void DeleteEmployee_NonExistingId_ReturnsFalse()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int nonExistingId = 999;
            int countBefore = service.GetTotalEmployeeCount();

            // Act
            bool result = service.DeleteEmployee(nonExistingId);
            int countAfter = service.GetTotalEmployeeCount();

            // Assert
            Assert.False(result, "DeleteEmployee should return false when ID is not found.");
            Assert.Equal(countBefore, countAfter);
        }

        // =========================================================================
        // 5. EXTRA FUNCTION TESTS: CalculateBonus ([Theory] & Exception Tests)
        // =========================================================================

        /// <summary>
        /// Parameterized Test: Tests bonus calculation for multiple rating tiers.
        /// Employee 101 has Salary = 60,000.
        /// - Rating 4.8 (>= 4.5) => 20% = 12,000
        /// - Rating 4.5 (boundary) => 20% = 12,000
        /// - Rating 3.5 (>= 3.0) => 10% = 6,000
        /// - Rating 3.0 (boundary) => 10% = 6,000
        /// - Rating 2.0 (< 3.0)  => 5%  = 3,000
        /// </summary>
        [Theory]
        [InlineData(4.8, 12000)]
        [InlineData(4.5, 12000)]
        [InlineData(3.5, 6000)]
        [InlineData(3.0, 6000)]
        [InlineData(2.0, 3000)]
        public void CalculateBonus_ValidRatings_ReturnsExpectedBonus(double rating, double expectedBonus)
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int employeeId = 101; // Salary = 60000

            // Act
            double actualBonus = service.CalculateBonus(employeeId, rating);

            // Assert
            Assert.Equal(expectedBonus, actualBonus);
        }

        /// <summary>
        /// Negative/Exception Test: Performance rating must be within 1.0 to 5.0.
        /// Values outside this range should throw ArgumentOutOfRangeException.
        /// </summary>
        [Fact]
        public void CalculateBonus_RatingOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int employeeId = 101;
            double invalidRating = 6.0; // Above 5.0

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateBonus(employeeId, invalidRating));
        }

        /// <summary>
        /// Negative/Exception Test: Bonus calculation for non-existing employee ID.
        /// Should throw ArgumentException.
        /// </summary>
        [Fact]
        public void CalculateBonus_NonExistingEmployee_ThrowsArgumentException()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int nonExistingId = 999;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.CalculateBonus(nonExistingId, 4.0));
        }

        // =========================================================================
        // 6. EXTRA FUNCTION TESTS: CalculateAnnualSalary & Department Filter
        // =========================================================================

        /// <summary>
        /// Tests calculating annual salary (monthly salary * 12).
        /// Employee 101 has monthly salary of 60,000 => Annual = 720,000.
        /// </summary>
        [Fact]
        public void CalculateAnnualSalary_ExistingEmployee_ReturnsTwelveTimesMonthlySalary()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            int employeeId = 101; // Salary = 60,000
            double expectedAnnual = 60000 * 12; // 720,000

            // Act
            double actualAnnual = service.CalculateAnnualSalary(employeeId);

            // Assert
            Assert.Equal(expectedAnnual, actualAnnual);
        }

        /// <summary>
        /// Tests filtering employees by department name.
        /// Expected: Returns all employees whose department matches (case-insensitive).
        /// </summary>
        [Fact]
        public void GetEmployeesByDepartment_ExistingDepartment_ReturnsMatchingEmployees()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();
            string department = "IT";

            // Act
            List<Employee> itEmployees = service.GetEmployeesByDepartment(department);

            // Assert
            Assert.NotNull(itEmployees);
            Assert.NotEmpty(itEmployees);
            // Verify every returned employee belongs to IT department
            Assert.All(itEmployees, emp => Assert.Equal("IT", emp.Department, ignoreCase: true));
        }

        /// <summary>
        /// Negative Test: Searching for a non-existing department.
        /// Expected: Returns an empty list, not null.
        /// </summary>
        [Fact]
        public void GetEmployeesByDepartment_NonExistingDepartment_ReturnsEmptyList()
        {
            // Arrange
            IEmployeeOperations service = new EmployeeService();

            // Act
            List<Employee> results = service.GetEmployeesByDepartment("Marketing");

            // Assert
            Assert.NotNull(results);
            Assert.Empty(results);
        }
    }
}
