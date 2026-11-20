using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Middleware.Models;

namespace Middleware.Operations
{
    public interface IEmployeeOperations
    {
        List<Employee> GetAll();
    }
}