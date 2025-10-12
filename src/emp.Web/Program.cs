using Microsoft.EntityFrameworkCore;
using Serilog;
using emp.Infrastructure.Repositories;
using emp.Application.Interface.Repositories;
using emp.Application.Interface.Services;
using emp.Application.Service;
using emp.Infrastructure.Context;  // 

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug() // log Debug and above
    .WriteTo.Console() // log to console
    .WriteTo.File("logs/emp-log-.txt", rollingInterval: RollingInterval.Day) // log to daily file
    .CreateLogger();

builder.Host.UseSerilog(); // Replace default logging with Serilog

// Register repositories
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEducationRepository, EducationRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IWorkHistoryRepository, WorkHistoryRepository>();

// Register services
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEducationService, EducationService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IWorkHistoryService, WorkHistoryService>();

// Add services to the container
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DbContext
builder.Services.AddSqlServer<AppDbContext>(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Create}/{id?}")
    .WithStaticAssets();

try
{
    Log.Information("Starting EmployeeMgt application...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start correctly");
}
finally
{
    Log.CloseAndFlush(); 
}
