using HRApp.EmployeeCore.Application.Internals.Query;
using HRApp.EmployeeCore.Domain.Model;

namespace HRApp.EmployeeCore.Domain.Port
{
    public interface IEmployeeRepoPort
    {
        Task SaveEmployee(Employee employee);
        Task<List<Employee>> GetEmployees();
        Task<Employee?> GetEmployee(FindEmpByIdQuery employeeId);
        Task DeleteEmployee(Employee employee);
    }
}
