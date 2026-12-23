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

        public async Task<Employee?> Execute(FindEmpByIdQuery empId)
        {
            return await employeeRepo.GetEmployee(empId);
        }
    }
}
