using HRApp.EmployeeCore.Application.Internals.Query;
using HRApp.EmployeeCore.Domain.Model;
using HRApp.EmployeeCore.Domain.Port;
using HRApp.EmployeeCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;



namespace HRApp.EmployeeCore.Infrastructure.Adapter
{
    public class EmployeeRepoAdapter : IEmployeeRepoPort
    {
        private readonly AppDbContext _dbContext;

        public EmployeeRepoAdapter(AppDbContext dbContext) { _dbContext = dbContext; }

        public async Task DeleteEmployee(Employee employee)
        {
            _dbContext.Employees.Remove(employee);
        }

        public Task<Employee?> GetEmployee(FindEmpByIdQuery id)
        {
            return _dbContext.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id.employeeId);
        }

        public Task<List<Employee>> GetEmployees()
        {
            return _dbContext.Employees.ToListAsync();
        }

        public Task SaveEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            _dbContext.Employees.Add(employee);

            _dbContext.SaveChangesAsync();

            Console.WriteLine("Employee successfully saved!!!");

            return Task.CompletedTask;
        }

        
    }
}
