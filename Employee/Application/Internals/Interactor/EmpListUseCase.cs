using HRApp.Employee.Application.Api.Dto;
using HRApp.Employee.Domain.Model;
using HRApp.Employee.Domain.Port;
using Microsoft.EntityFrameworkCore;


namespace HRApp.Employee.Application.Internals.Interactor
{
    public class EmpListUseCase
    {
        private readonly IEmployeeRepoPort _employeeRepo;

        public EmpListUseCase(IEmployeeRepoPort employeeRepo)
        {
            this._employeeRepo = employeeRepo;
        }

        //public async Task<List<BaseEmployee>> Execute()
        //{
        //    return await employeeRepo.GetEmployees();
        //}

        public async Task<List<IEmployeeDto>> Execute()
        {
            var employees = await _employeeRepo.GetEmployees();

            return employees
                .Select(employee => EmployeeDtoMapper.Handle(employee))
                .OrderBy(employee => employee.EmpName.LastName)
                .ToList();
        }
    }
}
