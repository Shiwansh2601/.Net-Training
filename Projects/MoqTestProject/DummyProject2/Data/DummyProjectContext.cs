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

    public virtual DbSet<Department> departments { get; set; }
    public virtual DbSet<Employee> employees { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fluent API is a design principle to define the relationships between tables, so that after migrations,we will get the structure of tablesbased oon fluent api.

        modelBuilder.Entity<Employee>()
        .HasKey(e => e.EId); 

        modelBuilder.Entity<Employee>()
        .HasOne(e=>e.departments)
        .WithMany(d=>d.employees)
        .HasForeignKey(f=>f.DId)
        .OnDelete(DeleteBehavior.Cascade);
    }
    
}
