using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;
using EmployeeAPI.Data;
using EmployeeAPI.Models;

namespace EmployeeApi.Repositories
{
    public class AccountRepository : IAccount
    {
        ShiwanshHcldbContext context;
        public AccountRepository(ShiwanshHcldbContext _context)
        {
            context = _context;
        }

        bool IAccount.AccountValidate(string email, string password)
        {
            string cleanEmail = email?.Trim() ?? string.Empty;
            string cleanPassword = password?.Trim() ?? string.Empty;

            var user = context.Accounts.FirstOrDefault(a => a.Email == cleanEmail && a.AccountPassword == cleanPassword);
            return user != null;
        }

        int IAccount.CreateAccount(Account account)
        {
            if (account == null)
                return 0;

            string cleanEmail = account.Email?.Trim() ?? string.Empty;
            if (context.Accounts.Any(a => a.Email == cleanEmail))
            {
                return -1; // Email already exists
            }

            account.Email = cleanEmail;
            account.AccountPassword = account.AccountPassword?.Trim();
            account.UserName = account.UserName?.Trim();

            context.Accounts.Add(account);
            context.SaveChanges();
            return account.AccountId; 
        }
    }
}