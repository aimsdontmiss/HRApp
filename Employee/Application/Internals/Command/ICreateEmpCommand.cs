using HRApp.Employee.Domain.Model;

namespace HRApp.Employee.Application.Internals.Command
{
    public interface ICreateEmpCommand
    {
        string FirstName { get; }
        string LastName { get; }
    }

    public sealed record CreateHourlyEmpCommand(
        string FirstName,
        string LastName,
        int Hours,
        double Wage
    ) : ICreateEmpCommand 
    {
        public EmployeeType EmployeeType =>
            EmployeeType.HourlyEmployee;
    }

    public sealed record CreateCommissionEmpCommand(
        string FirstName,
        string LastName,
        double GrossSales,
        double CommissionRate
    ) : ICreateEmpCommand
    {
        public EmployeeType EmployeeType =>
            EmployeeType.CommissionEmployee;
    }

    public sealed record CreateSalaryEmpCommand(
        string FirstName,
        string LastName,
        double WeeklySalary
    ) : ICreateEmpCommand
    {
        public EmployeeType EmployeeType =>
            EmployeeType.SalaryEmployee;
    }

    public sealed record CreateSalaryPlusCommissionEmpCommand(
        string FirstName,
        string LastName,
        double GrossSales,
        double CommissionRate,
        double Salary
    ) : ICreateEmpCommand
    {
        public EmployeeType EmployeeType =>
            EmployeeType.SalaryPlusCommissionEmployee;
    }



}
