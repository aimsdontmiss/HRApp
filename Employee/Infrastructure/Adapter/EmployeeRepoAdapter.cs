using HRApp.Employee.Application.Internals.Query;
using HRApp.Employee.Domain.Model;
using HRApp.Employee.Domain.Port;
using HRApp.Employee.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;



namespace HRApp.Employee.Infrastructure.Adapter
{
    public class EmployeeRepoAdapter : IEmployeeRepoPort
    {
        private readonly AppDbContext _dbContext;

        public EmployeeRepoAdapter(AppDbContext dbContext) { _dbContext = dbContext; }

        public async Task DeleteEmployee(BaseEmployee employee)
        {
            _dbContext.Employees.Remove(employee);

            await _dbContext.SaveChangesAsync();
        }

        public Task<BaseEmployee?> GetEmployee(FindEmpByIdQuery id)
        {
            return _dbContext.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id.employeeId);
        }

        public Task<List<BaseEmployee>> GetEmployees()
        {
            return _dbContext.Employees.ToListAsync();
        }

        public async Task SaveEmployee(BaseEmployee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            _dbContext.Employees.Add(employee);

            await _dbContext.SaveChangesAsync();

            Console.WriteLine("Employee successfully saved!!!");
        }

        
    }
}
