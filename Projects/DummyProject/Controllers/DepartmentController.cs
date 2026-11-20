using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DummyProject.Models;
using DummyProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace DummyProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        IDepartmentService departmentService;

        public DepartmentController(IDepartmentService _departmentService)   // DI
        {
            this.departmentService = _departmentService;
        }

        [HttpGet]
        [Route("List")]    //  Route for defining the url for GetAll  known as Attribute routing...
        public ActionResult GetAll()
        {

            return Ok(departmentService.GetAllDepartment());
        }


       // [HttpGet("{id}")]
         [HttpGet("by-id/{id:int}")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Department> GetById(int id)
        {
            var res = departmentService.GetById(id);
            if (res == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            return Ok(res);
        }

        
        [HttpPost]
        [Route("AddDepartment")]
        public ActionResult AddDepartment(Department department)
        {
            return Ok(departmentService.Add(department));

        }

        
         [HttpPut]
         [Route("UpdateDepartment")]
        public ActionResult UpdateDepartment(Department department)
        {
                 
            return Ok(departmentService.Update(department));

        }


       [HttpDelete("Delete/{id:int}")]
        public ActionResult DeleteDepartment(int id)
        {
            var result = departmentService.Delete(id);
            return Ok(result);
        }


    }
}