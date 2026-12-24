using HRApp.Employee.Application.Internals.Command;
using HRApp.Employee.Application.Internals.Query;
using HRApp.Employee.Domain.Port;
using HRApp.Employee.Infrastructure.Adapter;

namespace HRApp.Employee.Application.Internals.Interactor
{
    public class EmpDeleteUseCase
    {
        private readonly IEmployeeRepoPort _employeeRepo;

        public EmpDeleteUseCase(IEmployeeRepoPort employeeRepo)
        {
            this._employeeRepo = employeeRepo;
        }
        public async Task<bool> Execute(DeleteEmpCommand cmd)
        {
            var emp = await _employeeRepo.GetEmployee(new FindEmpByIdQuery(cmd.EmployeeId));

            if (emp == null)
            {
                Console.WriteLine($"Failed to delete Employee w/ ID {cmd.EmployeeId}");
                return false;
            }

            await _employeeRepo.DeleteEmployee(emp);
            Console.WriteLine($"Successfully deleted Employee w/ ID {cmd.EmployeeId}");
            return true;

        }
    }
}
