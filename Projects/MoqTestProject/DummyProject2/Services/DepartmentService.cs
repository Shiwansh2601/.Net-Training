using System;
using System.Collections.Generic;
using System.Linq;
using DummyProject.Models;
using DummyProject.Repositories;

namespace DummyProject.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository ;

        }

        public List<Department> GetAll()
        {
            return _departmentRepository.GetAll();
        }

        public List<Department> GetAllDepartments()
        {
            return GetAll();
        }

        public Department? GetById(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _departmentRepository.GetById(id);
        }

        public Department? GetDepartmentById(int id)
        {
            return GetById(id);
        }

        public Department? GetDepartmentWithEmployees(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _departmentRepository.GetAll().FirstOrDefault(d => d.DepartmentId == id);
        }

        public Department Add(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }
            return _departmentRepository.Add(department);
        }

        public Department AddDepartment(Department department)
        {
            return Add(department);
        }

        public Department? Update(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }
            return _departmentRepository.Update(department);
        }

        public Department? UpdateDepartment(Department department)
        {
            return Update(department);
        }

        public bool Delete(int id)
        {
            if (id <= 0)
            {
                return false;
            }
            return _departmentRepository.Delete(id) > 0;
        }

        public bool DeleteDepartment(int id)
        {
            return Delete(id);
        }
    }
}
