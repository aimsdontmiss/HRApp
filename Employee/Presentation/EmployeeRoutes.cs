using HRApp.EmployeeCore.Application.Internals.Query;
using HRApp.EmployeeCore.Application.Internals.Command;
using HRApp.EmployeeCore.Application.Internals.Interactor;

namespace HRApp.EmployeeCore.Presentation
{
    public class EmployeeRoutes
    {
        public static void Map(WebApplication app)
        {
            // Routes

            // GET: List All Employees 
            app.MapGet("/employee", async (EmpListUseCase uc) =>
            {
                var employees = await uc.Execute();

                return employees is null
                    ? Results.NotFound()
                    : Results.Ok(employees);
            });


            // Get: Employee by ID
            app.MapGet("/employee/{id}", async (EmpFindByIdUseCase uc, Guid id) =>
            {
                var emp = await uc.Execute(new FindEmpByIdQuery(id));

                return emp is null
                    ? Results.NotFound()
                    : Results.Ok(emp);
            });


            // Post: Create new Employee 
            app.MapPost("/employee/add", async (EmpCreateUseCase uc, CreateEmpCommand cmd) =>
            {
                var id = await uc.Execute(cmd);

                return Results.Created($"/employee/{id}", new { id });
            });



        }
    }
}
