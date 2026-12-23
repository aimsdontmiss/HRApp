using HRApp.EmployeeCore.Domain.Model;

namespace HRApp.EmployeeCore.Application.Internals.Command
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
