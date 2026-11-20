using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;

namespace EmployeeService.Operations
{
    public interface IAuthRepository
    {
        TblUsers Register(TblUsers user);

        TblUsers? Login(string email, string password);

        bool UserExists(string email);
    }
}
