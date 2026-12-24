using HRApp.EmployeeCore.Application.Api.Dto;
using HRApp.EmployeeCore.Domain.Model;
using HRApp.EmployeeCore.Domain.Port;
using Microsoft.EntityFrameworkCore;


namespace HRApp.EmployeeCore.Application.Internals.Interactor
{
    public class EmpListUseCase
    {
        private readonly IEmployeeRepoPort employeeRepo;

        public EmpListUseCase(IEmployeeRepoPort employeeRepo)
        {
            this.employeeRepo = employeeRepo;
        }

        //public async Task<List<BaseEmployee>> Execute()
        //{
        //    return await employeeRepo.GetEmployees();
        //}

        public async Task<List<IEmployeeDto>> Execute()
        {
            var employees = await employeeRepo.GetEmployees();

            return employees
                .Select(employee => EmployeeDtoMapper.Handle(employee))
                .ToList();
        }
    }
}
