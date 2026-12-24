using System.Text.Json.Serialization;

namespace HRApp.EmployeeCore.Application.Api.Dto
{
    public readonly record struct EmployeeName
    {
        public string FirstName { get; }
        public string LastName { get; }

        public string FullName => $"{FirstName} {LastName}";
        public string DisplayName => $"{LastName}, {FirstName}";

        public EmployeeName(string firstName, string lastName)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
        }
    }


    [JsonPolymorphic(TypeDiscriminatorPropertyName = "employeeType")]
    [JsonDerivedType(typeof(CommissionEmployeeDto), "commission")]
    [JsonDerivedType(typeof(HourlyEmployeeDto), "hourly")]
    [JsonDerivedType(typeof(SalaryEmployeeDto), "salary")]
    [JsonDerivedType(typeof(SalaryPlusCommissionEmployeeDto), "salary-plus-commission")]
    public interface IEmployeeDto
    {
        Guid EmpId { get; }
        EmployeeName EmpName { get; }

    }

    public sealed record CommissionEmployeeDto(
        Guid EmpId,
        EmployeeName EmpName,
        double GrossSales,
        double CommissionRate
    ) : IEmployeeDto;

    public sealed record HourlyEmployeeDto(
        Guid EmpId,
        EmployeeName EmpName,
        int Hours,
        double Wage
    ) : IEmployeeDto;

    public sealed record SalaryEmployeeDto(
        Guid EmpId,
        EmployeeName EmpName,
        double WeeklySalary
    ) : IEmployeeDto;

    public sealed record SalaryPlusCommissionEmployeeDto(
        Guid EmpId,
        EmployeeName EmpName,
        double GrossSales,
        double CommissionRate,
        double Salary
    ) : IEmployeeDto;
}
