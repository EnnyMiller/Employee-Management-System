using emp.Domain.Data;
public interface IEmployeeRepository
{
    Task<bool> CreateEmployee(Employee employee, CancellationToken cancellationToken = default);
    Task<Employee> GetEmail(string email, CancellationToken cancellationToken = default);
    Task<Employee> GetEmployeeById(Guid Id, CancellationToken cancellationToken = default);
    Task<List<Employee>> GetAllEmployee(CancellationToken cancellationToken = default);
    Task<Employee> UpdateEmployee(Employee updateEmployee, CancellationToken cancellationToken = default);
    Task<bool> DeleteEmployee(Guid Id, CancellationToken cancellationToken = default);

}