using HRApp.Employee.Domain.Model;

namespace HRApp.Employee.Application.Internals.Command
{
    public record CreateEmpCommand(
        string FirstName,
        string LastName,
        EmployeeType EmployeeType,
        int? Hours,
        double? Wage,
        double? GrossSales,
        double? CommissionRate,
        double? WeeklySalary,
        double? Salary
    );
}
