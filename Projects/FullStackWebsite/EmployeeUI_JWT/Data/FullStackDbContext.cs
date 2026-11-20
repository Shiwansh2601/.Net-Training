using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeUI_JWT.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeUI_JWT.Data
{
    public class FullStackDbContext:DbContext
    {
        
        public FullStackDbContext(DbContextOptions dbContextOptions):base(dbContextOptions)
        {
            
        }

        public DbSet<Account>Accounts{get;set;}

        public DbSet<Employee>Employees{get;set;}
    }
}