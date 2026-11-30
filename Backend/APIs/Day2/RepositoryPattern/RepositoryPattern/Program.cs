using Day1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepositoryPattern.Repositories.Abstraction;
using RepositoryPattern.Repositories.Implementation;
using RepositoryPattern.UoW;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers()
            .AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<DepiContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("depi"));
        });

        //builder.Services.AddScoped<EmployeeRepository>();
        builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        builder.Services.AddScoped<UnitOfWork>();
        builder.Services.AddScoped<IGenericRepository<Employee>, GenericRepository<Employee>>();
        builder.Services.AddScoped<IGenericRepository<Department>, GenericRepository<Department>>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}