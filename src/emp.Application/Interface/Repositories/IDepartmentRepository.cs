using emp.Domain.Data;

namespace emp.Application.Interface.Repositories
{
    public interface IDepartmentRepository
    {
        Task<bool> CreateDepartment(Department department, CancellationToken cancellationToken = default);
        Task<Department> GetDepartmentById(Guid id, CancellationToken cancellationToken = default);
        Task<List<Department>> GetAllDepartments(CancellationToken cancellationToken = default);
        Task<Department> UpdateDepartment(Department updatedDepartment, CancellationToken cancellationToken = default);
        Task<bool> DeleteDepartment(Guid id, CancellationToken cancellationToken = default);
    }
}
