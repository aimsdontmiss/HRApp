using HRApp.Employee.Domain;
using HRApp.Employee.Domain.Model;
using HRApp.Employee.Application.Internals.Interactor;
using HRApp.Employee.Domain.Port;
using HRApp.Employee.Infrastructure.Adapter;
using HRApp.Employee.Infrastructure.Persistence;
using HRApp.Employee.Presentation;
using Microsoft.EntityFrameworkCore;


namespace HRApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // CFG Settings
            
            // Register database context
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );



            // Custom services registry
            {/* ----------> PORTS & ADAPTERS <---------- */}
            // EmployeeCore
            builder.Services.AddScoped<IEmployeeRepoPort, EmployeeRepoAdapter>();

            // PayrollCore


            {/* ----------> USE-CASEs <---------- */}
            // EmployeeCore
            builder.Services.AddScoped<EmpListUseCase>();
            builder.Services.AddScoped<EmpFindByIdUseCase>();
            builder.Services.AddScoped<EmpCreateUseCase>();
            builder.Services.AddScoped<EmpDeleteUseCase>();

            // PayrollCore


            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();



            {/* ----------> ROUTE MAPPING <---------- */}
            EmployeeRoutes.Map(app);

            app.Run();
        }
    }
}
