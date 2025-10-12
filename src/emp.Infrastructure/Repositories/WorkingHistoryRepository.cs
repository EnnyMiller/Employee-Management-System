using emp.Application.Interface.Repositories;
using emp.Domain.Data;
using emp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace emp.Infrastructure.Repositories
{
    public class WorkHistoryRepository(AppDbContext _dbContext) : IWorkHistoryRepository
    {
        public async Task<bool> CreateWorkHistory(WorkHistory workHistory, CancellationToken cancellationToken = default)
        {
            await _dbContext.AddAsync(workHistory, cancellationToken);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<WorkHistory> GetWorkHistoryById(Guid id, CancellationToken cancellationToken = default)
        {
            var workHistory = await _dbContext.WorkHistories
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return workHistory;
        }

        public async Task<List<WorkHistory>> GetAllWorkHistories(CancellationToken cancellationToken = default)
        {
            var workHistories = await _dbContext.WorkHistories
                .ToListAsync(cancellationToken);
            return workHistories;
        }

        public async Task<WorkHistory> UpdateWorkHistory(WorkHistory updatedWorkHistory, CancellationToken cancellationToken = default)
        {
            _dbContext.Update(updatedWorkHistory);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return updatedWorkHistory;
            }
            return updatedWorkHistory;
        }

        public async Task<bool> DeleteWorkHistory(Guid id, CancellationToken cancellationToken = default)
        {
            var workHistory = await _dbContext.WorkHistories
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (workHistory != null)
            {
                _dbContext.Remove(workHistory);
                if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<List<WorkHistory>> GetWorkHistoryByEmployeeId(Guid employeeId, CancellationToken cancellationToken = default)
        {
            var workHistories = await _dbContext.WorkHistories
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync(cancellationToken);

            return workHistories;
        }
    }
}
