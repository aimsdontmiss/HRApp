namespace HRApp.Employee.Application.Internals.Command
{
    public record DeleteEmpCommand(
        Guid EmployeeId
    );
}
