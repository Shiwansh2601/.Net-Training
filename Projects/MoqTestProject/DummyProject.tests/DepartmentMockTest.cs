using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.DTO;
using DummyProject.Models;
using DummyProject.Repositories;
using DummyProject.Services;
using Moq;

namespace DummyProject.tests
{
    public class DepartmentMockTest
    {    

        [Fact]
        public void GetDepartment_ReturnsByID()
        {
            // Arrange

            Department department=new Department();
            department.DepartmentId=1;
            department.DepartmentName="Shiwansh";
            department.DepartmentLocation="Noida";
            

            // Now creating fake object of IDepartmentRepository.

            var mockRepo=new Mock<IDepartmentRepository>();  // mockRepo will be fake object of DepartmentRepository.

            mockRepo.Setup(t=>t.GetById(1)).Returns(department);

            var departmentService=new DepartmentService(mockRepo.Object);



            // Act

            var res=departmentService.GetById(1);


            // Assert

            Assert.Equal("Noida",res.DepartmentLocation);



        }
    }
}