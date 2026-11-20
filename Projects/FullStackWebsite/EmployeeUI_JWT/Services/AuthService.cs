using System;

using System.Collections.Generic;

using System.Linq;

using System.Threading.Tasks;

using EmployeeUI_JWT.Data;

using EmployeeUI_JWT.Models;

using EmployeeUI_JWT.Operations;

namespace EmployeeUI_JWT.Services

{

    public class AuthService : IAuthOperation

    {

        FullStackDbContext fullStackDbContext;

        public AuthService( FullStackDbContext fullStackDbContext)

        {

            this.fullStackDbContext=fullStackDbContext;

        }

        Account IAuthOperation.Login(string email, string password)

        {

            var users = fullStackDbContext.Accounts.FirstOrDefault(t => t.Email == email && t.Password == password);

      return users;

        }

        Account IAuthOperation.Register(Account user)

        {

           fullStackDbContext.Accounts.Add(user);
      fullStackDbContext.SaveChanges();

      return user;

        }

        bool IAuthOperation.UserExists(string email)

        {

            return fullStackDbContext.Accounts.Any(t => t.Email == email);
        }

    }

}