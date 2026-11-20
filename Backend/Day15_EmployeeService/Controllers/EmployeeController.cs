
using Day15_EmployeeService.Models;
using Day15_EmployeeService.Operations;
using Day15_EmployeeService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Day15_EmployeeService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        IEmployeeOperations employeeOperations = new EmployeeOperations();// Here we are using tight coupling..

        [HttpGet] // using this we can get data on browser
        [Route("list")]   // for making URL....  it is meant for routing ...
        public ActionResult GetEmployeeList()
        {
            return Ok(employeeOperations.GetEmployees());  // this data is comming from EmployeeOperation
        }



        [HttpPost] // using this we can post data on browser
        [Route("addEmployee")]   // for making URL....  it is meant for routing ...
        public ActionResult PostEmployeeList(Employee employee)
        {
            // save ke liye yha logic...
            return Ok(employeeOperations.CreateEmployee(employee));

        }
    }
}
