using EmployeeMGMTUsingDBFirst.DTOs;
using EmployeeMGMTUsingDBFirst.Models;
using EmployeeMGMTUsingDBFirst.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMGMTUsingDBFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentController(IDepartmentService service)
    {
        _service = service;
    }

    // GET: api/Department
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var departments = await _service.GetAllAsync();
        return Ok(departments);
    }

    // GET: api/Department/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var department = await _service.GetByIdAsync(id);

        if (department == null)
            return NotFound(new { message = "Department not found." });

        return Ok(department);
    }

    // POST: api/Department
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName,
            Location = dto.Location
        };

        var created = await _service.AddAsync(department);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.DepartmentId },
            created);
    }

    // PUT: api/Department/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName,
            Location = dto.Location
        };

        var updated = await _service.UpdateAsync(id, department);

        if (!updated)
            return NotFound(new { message = "Department not found." });

        return NoContent();
    }

    // DELETE: api/Department/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Department not found." });

        return NoContent();
    }
}