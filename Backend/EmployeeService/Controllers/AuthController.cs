using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using EmployeeService.DTO;
using EmployeeService.Models;
using EmployeeService.Operations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        IAuthRepository authRepository;

        private readonly IConfiguration _config;  // IConfiguring Interface is meant for  accessing the element of appsetting.json

        public AuthController(IAuthRepository _authRepository,IConfiguration config)
        {
            this.authRepository = _authRepository;
            this._config=config;

        }

        [HttpPost]
        [Route("AccountCreate")]
        public ActionResult Register(RegisterDTO registerDTO)
        {
            registerDTO.Email = registerDTO.Email.ToLower();

            // authRepository.UserExists(registerDTO.Email);


            if (authRepository.UserExists(registerDTO.Email))
            {
                return BadRequest("Email already exists");
            }

            TblUsers tblUsers = new TblUsers();
            tblUsers.FullName = registerDTO.FullName;
            tblUsers.Email = registerDTO.Email;
            tblUsers.Password = registerDTO.Password;


            return Ok(authRepository.Register(tblUsers)); // Wrong Create approach.....
        }



        [HttpPost]
        [Route("AccountLogin")]   // Attribute Routing......
        public ActionResult Login(LoginDTO loginDTO)   
        {
            // After login succesful , we have to create Token...
           var result= authRepository.Login(loginDTO.Email.ToLower(),loginDTO.Password);

           if (result == null)
            {
                return Unauthorized("Invalid email or password");
            }
             

             // we have to create a token....
            
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    result.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    result.Email!)
            };
            
            
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _config["Token"]!));


          
            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor =
                new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),

                    Expires = DateTime.Now.AddDays(1),

                    SigningCredentials = creds
                };


                var tokenHandler =
                new JwtSecurityTokenHandler();

            var finalToken =
                tokenHandler.CreateToken(tokenDescriptor);

            return Ok(
                new
                {
                    token =
                        tokenHandler.WriteToken(finalToken),

                    email = result.Email,

                    fullname = result.FullName
                });

        }



    }
}