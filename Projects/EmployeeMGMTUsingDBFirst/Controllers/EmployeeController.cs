using EmployeeMGMTUsingDBFirst.DTOs;
using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMGMTUsingDBFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    // GET: api/Employee
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAllAsync();
        return Ok(employees);
    }

    // GET: api/Employee/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);

        if (employee == null)
            return NotFound(new { message = "Employee not found." });

        return Ok(employee);
    }

    // POST: api/Employee
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            JobTitle = dto.JobTitle,
            Salary = dto.Salary,
            HireDate = dto.HireDate!.Value,
            DepartmentId = dto.DepartmentId
        };

        var created = await _service.AddAsync(employee);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.EmployeeId },
            created);
    }

    // PUT: api/Employee/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            JobTitle = dto.JobTitle,
            Salary = dto.Salary,
            HireDate = dto.HireDate!.Value,
            DepartmentId = dto.DepartmentId
        };

        var updated = await _service.UpdateAsync(id, employee);

        if (!updated)
            return NotFound(new { message = "Employee not found." });

        return NoContent();
    }

    // DELETE: api/Employee/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Employee not found." });

        return NoContent();
    }

    // GET: api/Employee/with-department
    [HttpGet("with-department")]
    public async Task<IActionResult> GetEmployeesWithDepartment()
    {
        var employees = await _service.GetEmployeesWithDepartmentAsync();
        return Ok(employees);
    }
}