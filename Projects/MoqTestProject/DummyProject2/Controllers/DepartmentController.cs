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
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        [HttpGet]
        [Route("List")]
        public ActionResult GetAllDepartments()
        {
            return Ok(departmentRepository.GetAll());
        }

        [HttpGet("Get/{Id}")]
        public ActionResult GetById([FromRoute]int Id)
        {
            var result = departmentRepository.GetById(Id);

            if(result==null)
                return NotFound();
            else
                return Ok(result);
        }

        [HttpPost]
        [Route("Create")]
        public ActionResult Create(Department department)
        {
            return Ok(departmentRepository.Add(department));
        }

        [HttpPut]
        [Route("Update")]
        public ActionResult Update(Department department)
        {
            return Ok(departmentRepository.Update(department));
        }

        [HttpDelete("Delete/{Id}")]
        public ActionResult Delete([FromRoute] int Id)
        {
            return Ok(departmentRepository.Delete(Id));
        }
    }
}
