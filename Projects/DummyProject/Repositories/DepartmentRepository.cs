using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Data;
using DummyProject.Models;

namespace DummyProject.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        DummyProjectContext dummyProjectContext;
        public DepartmentRepository(DummyProjectContext _dummyProjectContext)
        {
            this.dummyProjectContext=_dummyProjectContext;
        }
        int IDepartmentRepository.Add(Department department)
        {
            dummyProjectContext.Departments.Add(department);
            return dummyProjectContext.SaveChanges();
        }

        int IDepartmentRepository.Delete(int Id)
        {
            var Result= dummyProjectContext.Departments.FirstOrDefault(t=>t.DepartmentId==Id);
            dummyProjectContext.Remove(Result);
            return dummyProjectContext.SaveChanges();
        }

        List<Department> IDepartmentRepository.GetAll()
        {
            return dummyProjectContext.Departments.ToList();
        }

        Department IDepartmentRepository.GetById(int Id)
        {
            return dummyProjectContext.Departments.FirstOrDefault(t=>t.DepartmentId==Id);
        }

        int IDepartmentRepository.Update(Department department)
        {
            dummyProjectContext.Departments.Update(department);
            return dummyProjectContext.SaveChanges();
        }
    }
}