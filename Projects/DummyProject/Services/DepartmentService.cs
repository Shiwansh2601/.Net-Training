using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Models;
using DummyProject.Repositories;

namespace DummyProject.Services
{

  public class DepartmentService : IDepartmentService
  {    

    IDepartmentRepository departmentRepository;

    public DepartmentService(IDepartmentRepository _departmentRepository)
    {
        this.departmentRepository=_departmentRepository;

    }




    int IDepartmentService.Add(Department department)
    {
      return departmentRepository.Add(department);
    }

    int IDepartmentService.Delete(int id)
    {
      return departmentRepository.Delete(id);
    }

    List<Department> IDepartmentService.GetAllDepartment()
    {
      return departmentRepository.GetAll();
    }

    Department IDepartmentService.GetById(int id)
    {
      return departmentRepository.GetById(id);
    }

    int IDepartmentService.Update(Department department)
    {
      return departmentRepository.Update(department);
    }
  }
}