using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using EmployeeAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllEmployees();

            return Ok(employees);
        }

        [HttpGet("GetById/{id:int}")]
    
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetEmployeeById(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(Employee employee)
        {
            var result = await _service.AddEmployee(employee);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.EmployeeId },
                result);
        }

        [HttpPut("Update/{id:int}")]
    
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            var result = await _service.UpdateEmployee(id, employee);
            
            if (result == null)
                return NotFound();
          
            return Ok(result);
        }

        [HttpDelete("Delete/{id:int}")]
    
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteEmployee(id);

            if (!result)
                return NotFound();

            return Ok("Employee deleted successfully");
        }
    }
}