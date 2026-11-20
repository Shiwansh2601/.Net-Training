using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using EmployeeAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
    private readonly IAccount services;
    public AccountsController(IAccount services)
        {
            this.services=services;
        }
      [HttpPost("CreateAccount")]
        public IActionResult CreateAccount( Account account)
        {
        var res= services.CreateAccount(account);
        if(res==null)return BadRequest("Failed to create");
            return Ok("Account created sucessfully");
        }
        [HttpPost("ValidateUser")]
        public IActionResult AccountValidation(LoginDTO data)
        {
            var res=services.AccountValidate(data);
            if(res)return Ok(res);
            return BadRequest(res);
        }
    }
}