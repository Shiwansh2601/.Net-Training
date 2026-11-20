using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Data;
using EmployeeService.Models;
using EmployeeService.Operations;

namespace EmployeeService.Services
{
  public class AuthRepository : IAuthRepository
  {
    public EmployeeDbContext employeeDbContext;

    public AuthRepository(EmployeeDbContext _employeeDbContext)
    {
      this.employeeDbContext = _employeeDbContext;
    }

    TblUsers? IAuthRepository.Login(string email, string password)
    {
      var users = employeeDbContext.TblUsers.FirstOrDefault(t => t.Email == email && t.Password == password);

      return users;
    }

    TblUsers IAuthRepository.Register(TblUsers user)
    {
      employeeDbContext.TblUsers.Add(user);
      employeeDbContext.SaveChanges();

      return user;
    }

    bool IAuthRepository.UserExists(string email)
    {
      return employeeDbContext.TblUsers.Any(t => t.Email == email);
    }
  }
}
