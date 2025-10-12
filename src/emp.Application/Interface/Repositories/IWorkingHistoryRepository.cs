using emp.Domain.Data;

namespace emp.Application.Interface.Repositories
{
    public interface IWorkHistoryRepository
    {
        Task<bool> CreateWorkHistory(WorkHistory workHistory, CancellationToken cancellationToken = default);
        Task<WorkHistory> GetWorkHistoryById(Guid id, CancellationToken cancellationToken = default);
        Task<List<WorkHistory>> GetAllWorkHistories(CancellationToken cancellationToken = default);
        Task<WorkHistory> UpdateWorkHistory(WorkHistory updatedWorkHistory, CancellationToken cancellationToken = default);
        Task<bool> DeleteWorkHistory(Guid id, CancellationToken cancellationToken = default);
        Task<List<WorkHistory>> GetWorkHistoryByEmployeeId(Guid employeeId, CancellationToken cancellationToken = default);
    }
}
