using emp.Application.Interface.Repositories;
using emp.Domain.Data;
using emp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace emp.Infrastructure.Repositories
{
    public class DepartmentRepository(AppDbContext _dbContext) : IDepartmentRepository
    {
        public async Task<bool> CreateDepartment(Department department, CancellationToken cancellationToken = default)
        {
            await _dbContext.AddAsync(department, cancellationToken);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<Department> GetDepartmentById(Guid id, CancellationToken cancellationToken = default)
        {
            var department = await _dbContext.Departments
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return department;
        }

        public async Task<List<Department>> GetAllDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _dbContext.Departments
                .ToListAsync(cancellationToken);
            return departments;
        }

        public async Task<Department> UpdateDepartment(Department updatedDepartment, CancellationToken cancellationToken = default)
        {
            _dbContext.Update(updatedDepartment);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return updatedDepartment;
            }
            return updatedDepartment;
        }

        public async Task<bool> DeleteDepartment(Guid id, CancellationToken cancellationToken = default)
        {
            var department = await _dbContext.Departments
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (department != null)
            {
                _dbContext.Remove(department);
                if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
