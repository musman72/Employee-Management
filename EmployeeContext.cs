using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management
{
    public class EmployeeContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EmployeeDB;Integrated Security=True;Pooling=False");
        }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Employee>().HasKey(e => e.Id);
            modelBuilder.Entity<Employee>().Property(e => e.Id).ValueGeneratedNever();
            modelBuilder.Entity<Employee>().Property(e => e.Name);
            modelBuilder.Entity<Employee>().Property(e => e.FatherName);
            modelBuilder.Entity<Employee>().Property(e => e.Cnic);
            modelBuilder.Entity<Employee>().Property(e => e.Designation);
            modelBuilder.Entity<Employee>().Property(e => e.Salary);
            modelBuilder.Entity<Employee>().Property(e => e.Department);
            modelBuilder.Entity<Employee>().Property(e => e.HireDate);
        }

    }
}
