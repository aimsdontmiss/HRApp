using HRApp.Employee.Domain.Model;
using HRApp.Employee.Application.Internals.Command;
using HRApp.Employee.Domain.Port;


namespace HRApp.Employee.Application.Internals.Interactor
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

            await employeeRepo.SaveEmployee(emp);

            return emp.EmployeeId;

        }
    }
}


//using HRApp.EmployeeCore.Domain.Model;
//using HRApp.Employee.Application.Internals.Command;
//using HRApp.EmployeeCore.Domain.Port;

//namespace HRApp.EmployeeCore.Application.Internals.Interactor
//{
//    public class EmpCreateUseCase
//    {
//        private readonly IEmployeeRepoPort employeeRepo;

//        public EmpCreateUseCase(IEmployeeRepoPort employeeRepo)
//        {
//            this.employeeRepo = employeeRepo;
//        }

//        public async Task<Guid> Execute(ICreateEmpCommand cmd)
//        {
//            BaseEmployee emp;

//            switch (cmd)
//            {
//                case CreateHourlyEmpCommand hourly:
//                    emp = new HourlyEmployee(
//                        empType: hourly.EmployeeType,
//                        firstName: hourly.FirstName,
//                        lastName: hourly.LastName,
//                        hours: hourly.Hours,
//                        wage: hourly.Wage
//                    );
//                    break;

//                case CreateCommissionEmpCommand commission:
//                    emp = new CommissionEmployee(
//                        empType: commission.EmployeeType,
//                        firstName: commission.FirstName,
//                        lastName: commission.LastName,
//                        grossSales: commission.GrossSales,
//                        commissionRate: commission.CommissionRate
//                    );
//                    break;

//                case CreateSalaryEmpCommand salary:
//                    emp = new SalaryEmployee(
//                        empType: salary.EmployeeType,
//                        firstName: salary.FirstName,
//                        lastName: salary.LastName,
//                        weeklySalary: salary.WeeklySalary
//                    );
//                    break;

//                case CreateSalaryPlusCommissionEmpCommand salaryCommission:
//                    emp = new SalaryPlusCommissionEmployee(
//                        firstName: salaryCommission.FirstName,
//                        lastName: salaryCommission.LastName,
//                        grossSales: salaryCommission.GrossSales,
//                        commissionRate: salaryCommission.CommissionRate,
//                        salary: salaryCommission.Salary
//                    );
//                    break;

//                default:
//                    throw new NotSupportedException(
//                        $"Unsupported command type: {cmd.GetType().Name}"
//                    );
//            }

//            await employeeRepo.SaveEmployee(emp);

//            return emp.EmployeeId;
//        }
//    }
//}