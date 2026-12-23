using Microsoft.EntityFrameworkCore;
using HRApp.EmployeeCore.Domain.Model;
using HRApp.EmployeeCore.Domain.Port;


namespace HRApp.EmployeeCore.Application.Internals.Interactor
{
    public class EmpListUseCase
    {
        private readonly IEmployeeRepoPort employeeRepo;

        public EmpListUseCase(IEmployeeRepoPort employeeRepo)
        {
            this.employeeRepo = employeeRepo;
        }

        public async Task<List<Employee>> Execute()
        {
            return await employeeRepo.GetEmployees();
        }
    }
}
