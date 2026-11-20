using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Models;
using DummyProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DummyProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        [HttpGet("List")]
        public ActionResult GetAllEmployees()
        {
            return Ok(employeeRepository.GetAll());
        }

        [HttpDelete("Delete/{Id}")]
        public ActionResult DeleteRecord([FromRoute] int Id)
        {
            return Ok(employeeRepository.Delete(Id));
        }

        [HttpGet("GetById/{Id}")]
        public ActionResult GetById([FromRoute] int Id)
        {
            return Ok(employeeRepository.GetById(Id));
        }

        [HttpPut("Update")]
        public ActionResult Update(Employee employee)
        {
            return Ok(employeeRepository.Update(employee));
        }

        [HttpPost("Create")]
        public ActionResult Create(Employee employee)
        {
            return Ok(employeeRepository.Create(employee));
        }
    }
}
