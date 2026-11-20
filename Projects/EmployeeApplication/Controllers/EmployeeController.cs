using EmployeeApplication.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        public readonly EmployeeDbContext context;
        public EmployeeController(EmployeeDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = context.Employees.ToList();
            var employeePassports = context.EmployeePassports.ToList();

          
            List<EmployeeDetails> employeeDetailsList = new List<EmployeeDetails>();

            foreach (var employee in employees)
            {
                var passport = employeePassports.FirstOrDefault(p => p.EmpId == employee.EmpId);
                if (passport != null)
                {
                    EmployeeDetails employeeDetails = new EmployeeDetails
                    {
                        EmpId = employee.EmpId,
                        Ename = employee.Ename,
                        Email = employee.Email,
                        PassportId = passport.PassportId,
                        PassportNo = passport.PassportNo,
                        Expdate = passport.Expdate
                    };
                    employeeDetailsList.Add(employeeDetails);
                }
            }
            return Ok(employeeDetailsList);
        }


        [HttpPost]
        public IActionResult AddEmployee(EmployeeDetails obj)
        {
            var employee = new Employee
            {
                Ename = obj.Ename,
                Email = obj.Email
            };
            context.Employees.Add(employee);
            context.SaveChanges();
            var passport = new EmployeePassport
            {
                PassportNo = obj.PassportNo,
                Expdate = obj.Expdate,
                EmpId = employee.EmpId
            };

            context.EmployeePassports.Add(passport);
            context.SaveChanges();


            return Ok("Employee added successfully");
        }


        [HttpPut]
        public IActionResult UpdateEmployee(EmployeeDetails obj)
        {
            var employee = context.Employees.Find(obj.EmpId);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }
            
            employee.Ename = obj.Ename;
            employee.Email = obj.Email;
            context.Employees.Update(employee);
            context.SaveChanges();

            var passport = context.EmployeePassports.FirstOrDefault(p => p.EmpId == obj.EmpId);
            if (passport == null)
            {
                return NotFound("Employee passport not found");
            }
            passport.PassportNo = obj.PassportNo;
            passport.Expdate = obj.Expdate;
            context.EmployeePassports.Update(passport);
            context.SaveChanges();
            return Ok("Employee updated successfully");
        }

        [HttpDelete]

        public IActionResult DeleteEmployee(int empId)
        {
            var employee = context.Employees.Find(empId);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            context.Employees.Remove(employee);
            context.SaveChanges();
            var passport = context.EmployeePassports.FirstOrDefault(p => p.EmpId == empId);
            if (passport == null)
            {
                return NotFound("EmployeePassport not found");
            }
            context.EmployeePassports.Remove(passport);
            context.SaveChanges();
            
            return Ok("Employee deleted successfully");
        }

    }
}
