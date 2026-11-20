using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;

namespace EmployeeAPI.Repository
{
    public interface IAccount
    {
        Account CreateAccount(Account account);
        Boolean AccountValidate(LoginDTO data);

    }
}