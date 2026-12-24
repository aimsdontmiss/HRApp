using HRApp.EmployeeCore.Application.Api.Dto;
using HRApp.EmployeeCore.Application.Internals.Query;
using HRApp.EmployeeCore.Domain.Model;
using HRApp.EmployeeCore.Domain.Port;

namespace HRApp.EmployeeCore.Application.Internals.Interactor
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
