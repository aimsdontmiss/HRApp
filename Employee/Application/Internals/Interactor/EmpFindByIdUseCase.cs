using HRApp.Employee.Application.Api.Dto;
using HRApp.Employee.Application.Internals.Query;
using HRApp.Employee.Domain.Model;
using HRApp.Employee.Domain.Port;

namespace HRApp.Employee.Application.Internals.Interactor
{
    public class EmpFindByIdUseCase
    {
        private readonly IEmployeeRepoPort employeeRepo;

        public EmpFindByIdUseCase(IEmployeeRepoPort employeeRepo)
        {
            this.employeeRepo = employeeRepo;
        }

        //public async Task<BaseEmployee?> Execute(FindEmpByIdQuery empId)
        //{
        //    return await employeeRepo.GetEmployee(empId);
        //}

        public async Task<IEmployeeDto?> Execute(FindEmpByIdQuery empId)
        {
            var employee = await employeeRepo.GetEmployee(empId);

            if (employee == null)
            {
                return null;
            }

            return EmployeeDtoMapper.Handle(employee);
        }
    }
}
