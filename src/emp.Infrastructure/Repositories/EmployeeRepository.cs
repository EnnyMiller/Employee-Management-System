using emp.Application.Interface.Repositories;
using emp.Domain.Data;
using emp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace emp.Infrastructure.Repositories;


public class EmployeeRepository(AppDbContext _dbContext) : IEmployeeRepository
{
    public async Task<bool> CreateEmployee(Employee employee, CancellationToken cancellationToken = default)
    {
        await _dbContext.AddAsync(employee, cancellationToken);
        if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
        {
            return true;
        }
        return false;

    }
    public async Task<Employee> GetEmail(string email, CancellationToken cancellationToken = default)
    {
        var Employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Email == email);
        return Employee;
    }

    public async Task<Employee> GetEmployeeById(Guid Id, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.Employees
        .Include(x => x.Department)
        .FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
        return employee;
    }

    public async Task<List<Employee>> GetAllEmployee(CancellationToken cancellationToken = default)
    {
        var employees = await _dbContext.Employees
        .Include(x => x.Department)
        .ToListAsync(cancellationToken);
        return employees;
    }
    public async Task<Employee> UpdateEmployee(Employee updateEmployee, CancellationToken cancellationToken = default)
    {
        _dbContext.Update(updateEmployee);
        if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
        {
            return updateEmployee;
        }
        return updateEmployee;
        
    }
    public async Task<bool> DeleteEmployee(Guid Id, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
        if (employee != null)
        {
            _dbContext.Remove(employee);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)  
            {
                return true;
            }
        }
        return false;
    }

}