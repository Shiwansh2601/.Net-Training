using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeUI_JWT.Models;

namespace EmployeeUI_JWT.Operations
{
    public interface IAuthOperation
    {
        Account Register(Account user);

        Account Login(string email, string password);

        bool UserExists(string email);
    }
}