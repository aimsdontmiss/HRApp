using HRApp.EmployeeCore.Domain.Model;

namespace HRApp.EmployeeCore.Application.Api.Dto
{
    public class EmployeeDtoMapper
    {
        public static IEmployeeDto Handle(BaseEmployee employee)
        {
            switch (employee)
            {
                case SalaryPlusCommissionEmployee e:
                    return new SalaryPlusCommissionEmployeeDto(
                        e.EmployeeId,
                        new EmployeeName(e.FirstName, e.LastName),
                        e.GrossSales,
                        e.CommissionRate,
                        e.Salary
                    );

                case CommissionEmployee e:
                    return new CommissionEmployeeDto(
                        e.EmployeeId,
                        new EmployeeName(e.FirstName, e.LastName),
                        e.GrossSales,
                        e.CommissionRate
                    );

                case HourlyEmployee e:
                    return new HourlyEmployeeDto(
                        e.EmployeeId,
                        new EmployeeName(e.FirstName, e.LastName),
                        e.Hours,
                        e.Wage
                    );

                case SalaryEmployee e:
                    return new SalaryEmployeeDto(
                        e.EmployeeId,
                        new EmployeeName(e.FirstName, e.LastName),
                        e.WeeklySalary
                    );

                default:
                    throw new NotSupportedException(
                        $"Unsupported employee type: {employee.GetType().Name}"
                    );
            }
        }
    }
}
