using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeUI_JWT.Operations;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeUI_JWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        IAuthOperation authOperation;
        private readonly IConfiguration _config;//IConfiguration Interface is meant for accessing the element of appsettings.

        public AuthController(IAuthOperation _authOperation, IConfiguration config)

        {

            this.authOperation = _authOperation;

            this._config = config;

        }
    }
}