using System;
using System.Collections.Generic;
using DummyProject.Models;
using Microsoft.EntityFrameworkCore;

namespace DummyProject.Data;

public  class DummyProjectContext : DbContext
{
    
    public DummyProjectContext()
    {
    }

    public DummyProjectContext(DbContextOptions<DummyProjectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    

    
    
}
