
using System;
using System.Collections.Generic;
using System.Linq;
using DummyProject.Data;
using DummyProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DummyProject.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ILogger<DepartmentRepository> logger;
        private readonly DummyProjectContext dummyProjectContext; // To interact with the database

        public DepartmentRepository(
            DummyProjectContext dummyProjectContext,
            ILogger<DepartmentRepository> logger)
        {
            this.dummyProjectContext = dummyProjectContext;
            this.logger = logger;
        }

        Department IDepartmentRepository.Add(Department department)
        {
            dummyProjectContext.departments.Add(department);
            dummyProjectContext.SaveChanges();
            return department;
        }

        int IDepartmentRepository.Delete(int Id)
        {
            var result = dummyProjectContext.departments
                .FirstOrDefault(a => a.DepartmentId == Id);

            if (result == null)
            {
                return 0;
            }

            dummyProjectContext.departments.Remove(result);
            return dummyProjectContext.SaveChanges();
        }

        List<Department> IDepartmentRepository.GetAll()
        {
            // Include loads the related employees.
            return dummyProjectContext.departments
                .Include(t => t.employees)
                .ToList();
        }

        Department IDepartmentRepository.GetById(int Id)
        {
            try
            {
                var result = dummyProjectContext.departments
                    .FirstOrDefault(a => a.DepartmentId == Id);

                logger.LogInformation(
                    "Department Info fetched for DepartmentId: {DepartmentId}",
                    Id);

                return result;
            }
            catch (Exception e)
            {
                logger.LogError(
                    e,
                    "Error while fetching Department {DepartmentId}",
                    Id);

                throw; // Return the exception to the service layer.
            }
        }

        Department IDepartmentRepository.Update(Department department)
        {
            dummyProjectContext.departments.Update(department);
            dummyProjectContext.SaveChanges();
            return department;
        }
    }
}
