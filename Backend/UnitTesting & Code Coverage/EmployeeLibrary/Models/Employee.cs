using System;

namespace EmployeeLibrary.Models
{
    
    public class Employee
    {
    
        public int Id { get; set; }

    
        public string Name { get; set; } = string.Empty;

    
        public int Age { get; set; }

        // Department where the employee works (e.g., "IT", "HR", "Finance")
        public string Department { get; set; } = string.Empty;

        // Monthly salary of the employee
        public double Salary { get; set; }

        // Parameterless constructor (useful for object initializers)
        public Employee()
        {
        }

        // Parameterized constructor (easy to initialize new objects in one line)
        public Employee(int id, string name, int age, string department, double salary)
        {
            Id = id;
            Name = name;
            Age = age;
            Department = department;
            Salary = salary;
        }

        // Simple helper method to display employee info in UI and console
        public override string ToString()
        {
            return $"[ID: {Id}] Name: {Name}, Age: {Age}, Dept: {Department}, Salary: ${Salary:F2}";
        }
    }
}
