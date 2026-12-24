using System.Runtime.InteropServices;

namespace HRApp.EmployeeCore.Application.Internals.Query
{
    public record FindEmpByIdQuery(Guid employeeId);
}
