using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.DTO;
using EmployeeService.Models;
using EmployeeService.Operations;
using EmployeeService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// Controllers for crud operaations............

namespace EmployeeService.Controllers
{
    [ApiController]
    [Authorize]  // Filter as middleware..
    [Route("api/[controller]")]               // http:localhost:5000/api/Employee/list
    public class EmployeeController : ControllerBase
    {
        IEmployeeOperations employeeOperations=new EmployeeOperations();// Here we are using tight coupling..

        [HttpGet] // using this we can get data on browser
        [Route("list")]   // for making URL....  it is meant for routing ...
         public ActionResult GetEmployeeList()
        {
           return Ok(employeeOperations.GetEmployees());  // this data is comming from EmployeeOperation
        }



        [HttpPost] // using this we can post data on browser
        [Route("addEmployee")]   // for making URL....  it is meant for routing ...
         public ActionResult PostEmployeeList(EmployeeDTO employeeDTO)
        {
             
             Employee obj =new Employee();
             obj.EmpName=employeeDTO.EmpName;  //Assigning member-wise ..
             obj.DeptID=employeeDTO.DeptID;
             obj.Salary=employeeDTO.Salary;
             
         return Ok(employeeOperations.CreateEmployee(obj));
            
        }
    }
}