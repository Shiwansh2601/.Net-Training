using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Middleware.Operations;

namespace Middleware.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
         IEmployeeOperations employeeOperations;

         public EmployeeController(IEmployeeOperations employeeOperations)
         {
               this.employeeOperations=employeeOperations;
         }
        


        [HttpGet]
        public ActionResult List()
        {
            return Ok(employeeOperations.GetAll());

        }
    }
}