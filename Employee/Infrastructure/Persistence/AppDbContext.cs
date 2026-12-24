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

            modelBuilder.Entity<BaseEmployee>().ToTable("Employee");

            modelBuilder.Entity<BaseEmployee>()
                .HasKey(e => e.EmployeeId);

            modelBuilder.Entity<BaseEmployee>()
                .HasDiscriminator(e => e.EmpType)
                .HasValue<CommissionEmployee>(EmployeeType.CommissionEmployee)
                .HasValue<HourlyEmployee>(EmployeeType.HourlyEmployee)
                .HasValue<SalaryEmployee>(EmployeeType.SalaryEmployee)
                .HasValue<SalaryPlusCommissionEmployee>(
                    EmployeeType.SalaryPlusCommissionEmployee);
        }


        public DbSet<BaseEmployee> Employees => Set<BaseEmployee>();
        public DbSet<HourlyEmployee> HourlyEmployees => Set<HourlyEmployee>();
        public DbSet<CommissionEmployee> CommissionEmployees => Set<CommissionEmployee>();
        public DbSet<SalaryEmployee> SalaryEmployees => Set<SalaryEmployee>();
        public DbSet<SalaryPlusCommissionEmployee> SalaryPlusEmployees => Set<SalaryPlusCommissionEmployee>();
    }
}
