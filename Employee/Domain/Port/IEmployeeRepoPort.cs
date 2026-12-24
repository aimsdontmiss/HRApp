using HRApp.Employee.Application.Internals.Query;
using HRApp.Employee.Domain.Model;

namespace HRApp.Employee.Domain.Port
{
    public interface IEmployeeRepoPort
    {
        Task SaveEmployee(BaseEmployee employee);
        Task<List<BaseEmployee>> GetEmployees();
        Task<BaseEmployee?> GetEmployee(FindEmpByIdQuery employeeId);
        Task DeleteEmployee(BaseEmployee employee);
    }
}
