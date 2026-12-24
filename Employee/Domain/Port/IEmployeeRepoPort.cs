using HRApp.EmployeeCore.Application.Internals.Query;
using HRApp.EmployeeCore.Domain.Model;

namespace HRApp.EmployeeCore.Domain.Port
{
    public interface IEmployeeRepoPort
    {
        Task SaveEmployee(BaseEmployee employee);
        Task<List<BaseEmployee>> GetEmployees();
        Task<BaseEmployee?> GetEmployee(FindEmpByIdQuery employeeId);
        Task DeleteEmployee(BaseEmployee employee);
    }
}
