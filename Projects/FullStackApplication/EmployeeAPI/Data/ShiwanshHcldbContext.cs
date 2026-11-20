using System;
using System.Collections.Generic;
using EmployeeApi.Models;
using EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Data;

public partial class ShiwanshHcldbContext : DbContext
{
    public ShiwanshHcldbContext()
    {
    }

    public ShiwanshHcldbContext(DbContextOptions<ShiwanshHcldbContext> options)
        : base(options)
    {
    }

   public virtual DbSet<Account> Accounts { get; set; }    
    public virtual DbSet<Employee> Employees { get; set; }
/*
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=FullStackApplication;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True");
        }
    }


*/
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__Accounts__349DA5A614C2711C");

            entity.ToTable("Accounts");

            entity.Property(e => e.AccountId).HasColumnName("AccountId");
            entity.Property(e => e.AccountPassword)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });
        modelBuilder.Entity<Employee>(entity =>
{
    entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F117A200588");

    entity.Property(e => e.Department)
        .HasMaxLength(50)
        .IsUnicode(false);
    entity.Property(e => e.Email)
        .HasMaxLength(100)
        .IsUnicode(false);
    entity.Property(e => e.EmployeeName)
        .HasMaxLength(100)
        .IsUnicode(false);
    entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");
});

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
