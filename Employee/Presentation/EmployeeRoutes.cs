using HRApp.Employee.Application.Internals.Query;
using HRApp.Employee.Application.Internals.Command;
using HRApp.Employee.Application.Internals.Interactor;
using HRApp.Employee.Application.Internals.Command;
using Microsoft.AspNetCore.Mvc;

namespace HRApp.Employee.Presentation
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
            app.MapPost("/employee/add", async (
                EmpCreateUseCase uc,
                [FromBody] CreateEmpCommand cmd) =>
            {
                var id = await uc.Execute(cmd);

                return Results.Created($"/employee/{id}", new { id });
            });


            // Post: Delete existing Employee 
            app.MapDelete("/employee/delete", async (
                EmpDeleteUseCase uc, 
                [FromBody] DeleteEmpCommand cmd) =>
            {
                try
                {
                    await uc.Execute(new DeleteEmpCommand(cmd.EmployeeId));
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}");
                }
                
            });


            //app.MapPost("/employee/add", async (
            //    EmpCreateUseCase createUc,
            //    EmpFindByIdUseCase findUc,
            //    CreateEmpCommand cmd) => 
            //{
            //    var id = await createUc.Execute(cmd);
            //    var emp = await findUc.Execute(new FindEmpByIdQuery(id));

            //    return Results.Created($"/employee/{id}", emp);

            //});

            //app.MapPost("/employee/add", async (EmpCreateUseCase uc, ICreateEmpCommand cmd) =>
            //{
            //    var id = await uc.Execute(cmd);

            //    return Results.Created($"/employee/{id}", new { id });
            //});


        }
    }
}
