using HRApp.EmployeeCore.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HRApp.EmployeeCore.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) 
        {
            Console.WriteLine($"Database: {Database.GetDbConnection().Database}");

            Console.WriteLine($"Server: {Database.GetDbConnection().DataSource}");

            Console.WriteLine($"Connection: {Database.GetDbConnection().ConnectionString}");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>().ToTable("Employee");

            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmployeeId);

            modelBuilder.Entity<Employee>()
                .HasDiscriminator(e => e.EmpType)
                .HasValue<CommissionEmployee>(EmployeeType.CommissionEmployee)
                .HasValue<HourlyEmployee>(EmployeeType.HourlyEmployee)
                .HasValue<SalaryEmployee>(EmployeeType.SalaryEmployee)
                .HasValue<SalaryPlusCommissionEmployee>(
                    EmployeeType.SalaryPlusCommissionEmployee);

            //modelBuilder.Entity<CommissionEmployee>().HasData(
            //    new
            //    {
            //        EmployeeId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            //        EmpType = EmployeeType.CommissionEmployee,
            //        FirstName = "John",
            //        LastName = "Smith",
            //        GrossSales = 15000.0,
            //        CommissionRate = 0.10
            //    }
            //);
        }


        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<HourlyEmployee> HourlyEmployees => Set<HourlyEmployee>();
        public DbSet<CommissionEmployee> CommissionEmployees => Set<CommissionEmployee>();
        public DbSet<SalaryEmployee> SalaryEmployees => Set<SalaryEmployee>();
        public DbSet<SalaryPlusCommissionEmployee> SalaryPlusEmployees => Set<SalaryPlusCommissionEmployee>();
    }
}
