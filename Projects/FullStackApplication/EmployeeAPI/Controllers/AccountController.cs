using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        IAccount account;

        public AccountController(IAccount _account)
        {
            account = _account;
        }

        // POST: api/Account/Signup
        [HttpPost("Signup")]
        public IActionResult Signup(Account acc)
        {
            if (acc == null || string.IsNullOrWhiteSpace(acc.Email) || string.IsNullOrWhiteSpace(acc.AccountPassword))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            try
            {
                int id = account.CreateAccount(acc);
                if (id == -1)
                {
                    return BadRequest(new { message = "Email is already registered. Please login." });
                }

                return Ok(new { message = "Account created successfully", accountId = id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating account", detail = ex.Message });
            }
        }

        // POST: api/Account/Login
        [HttpPost("Login")]
        public IActionResult Login(Account acc)
        {
            if (acc == null || string.IsNullOrWhiteSpace(acc.Email) || string.IsNullOrWhiteSpace(acc.AccountPassword))
            {
                return BadRequest(new { message = "Invalid email or password" });
            }

            try
            {
                bool isValid = account.AccountValidate(acc.Email, acc.AccountPassword);

                if (isValid)
                {
                    return Ok(new { message = "Login successful" });
                }

                return BadRequest(new { message = "Invalid email or password" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error validating account", detail = ex.Message });
            }
        }
    }
}
