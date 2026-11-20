using System;
using System.Collections.Generic;
using System.Linq;
using DummyProject.Models;
using DummyProject.Repositories;

namespace DummyProject.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public List<Employee> GetAll()
        {
            return _employeeRepository.GetAll();
        }

        public List<Employee> GetAllEmployees()
        {
            return GetAll();
        }

        public Employee? GetById(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _employeeRepository.GetById(id);
        }

        public Employee? GetEmployeeById(int id)
        {
            return GetById(id);
        }

        public List<Employee> GetEmployeesByDepartmentId(int departmentId)
        {
            if (departmentId <= 0)
            {
                return new List<Employee>();
            }
            return _employeeRepository.GetAll()
                .Where(e => e.DId == departmentId)
                .ToList();
        }

        public int Create(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }
            return _employeeRepository.Create(employee);
        }

        public int AddEmployee(Employee employee)
        {
            return Create(employee);
        }

        public int Update(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }
            return _employeeRepository.Update(employee);
        }

        public int UpdateEmployee(Employee employee)
        {
            return Update(employee);
        }

        public string Delete(int id)
        {
            if (id <= 0)
            {
                return "Invalid Id";
            }
            return _employeeRepository.Delete(id);
        }

        public string DeleteEmployee(int id)
        {
            return Delete(id);
        }
    }
}
