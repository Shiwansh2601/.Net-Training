using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeApi.Models;

namespace EmployeeApi.Interfaces
{
    public interface IAccount
    {
        int CreateAccount(Account account);
        Boolean AccountValidate(String email, String password);
    }
}