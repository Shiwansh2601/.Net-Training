using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using EmployeeAPI.Repository;
namespace EmployeeAPI.Services
{
    public class AccountServices : IAccount
    {
       HcltrainingDbAzureContext db;
      public  AccountServices (HcltrainingDbAzureContext db)
        {
            this.db=db;
        }

        bool IAccount.AccountValidate(LoginDTO data)
        {
            var finder= db.Accounts.FirstOrDefault(t=>t.Email==data.usermail);
            if (finder != null)
            {
                if(finder.AccountPassword==data.passcode)return true;
            }
            return false;
        }

        Account IAccount.CreateAccount(Account account)
        {
             account.AccountId = 0;
             db.Accounts.Add(account);
             db.SaveChanges();
             return account ;
        }
    }
}