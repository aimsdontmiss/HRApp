using HRApp.EmployeeCore.Domain.Model;
using HRApp.EmployeeCore.Application.Internals.Command;
using HRApp.EmployeeCore.Domain.Port;


namespace HRApp.EmployeeCore.Application.Internals.Interactor
{
    public class EmpCreateUseCase
    {
        private readonly IEmployeeRepoPort employeeRepo;

        public EmpCreateUseCase(IEmployeeRepoPort employeeRepo)
        {
            this.employeeRepo = employeeRepo;
        }

        public async Task<Guid> Execute(CreateEmpCommand cmd)
        {
            BaseEmployee emp;

            switch (cmd.EmployeeType)
            {
                case EmployeeType.CommissionEmployee:
                    emp = new CommissionEmployee(
                        empType: cmd.EmployeeType,
                        firstName: cmd.FirstName,
                        lastName: cmd.LastName,
                        grossSales: cmd.GrossSales
                            ?? throw new ArgumentException("Gross sales is REQUIRED."),
                        commissionRate: cmd.CommissionRate
                            ?? throw new ArgumentException("Commission rate is REQUIRED.")
                    );
                    break;

                case EmployeeType.HourlyEmployee:
                    emp = new HourlyEmployee(
                        empType: cmd.EmployeeType,
                        firstName: cmd.FirstName,
                        lastName: cmd.LastName,
                        hours: cmd.Hours
                            ?? throw new ArgumentException("Hours is REQUIRED."),
                        wage: cmd.Wage
                            ?? throw new ArgumentException("Wage is REQUIRED.")
                    );
                    break;

                case EmployeeType.SalaryEmployee:
                    emp = new SalaryEmployee(
                        empType: cmd.EmployeeType,
                        firstName: cmd.FirstName,
                        lastName: cmd.LastName,
                        weeklySalary: cmd.WeeklySalary
                            ?? throw new ArgumentException("Weekly Salary is REQUIRED.")
                    );
                    break;

                case EmployeeType.SalaryPlusCommissionEmployee:
                    emp = new SalaryPlusCommissionEmployee(
                        firstName: cmd.FirstName,
                        lastName: cmd.LastName,
                        grossSales: cmd.GrossSales
                            ?? throw new ArgumentException("Hours is REQUIRED."),
                        commissionRate: cmd.CommissionRate
                            ?? throw new ArgumentException("Commission Rate is required."),
                        salary: cmd.Salary
                            ?? throw new ArgumentException("Salary is reequired.")
                    );
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(cmd.EmployeeType));
            }

            try
            {
                await employeeRepo.SaveEmployee(emp);
            }
            catch(Exception ex) {
                throw new Exception($"Error Create Emp Use Case: {ex.ToString()}");
                
            }

            return emp.EmployeeId;

        }
    }
}
