using emp.Domain.Data;

namespace emp.Application.Interface.Repositories
{
    public interface IEducationRepository
    {
        Task<bool> CreateEducation(Education education, CancellationToken cancellationToken = default);
        Task<Education> GetEducationById(Guid id, CancellationToken cancellationToken = default);
        Task<List<Education>> GetAllEducation(CancellationToken cancellationToken = default);
        Task<Education> UpdateEducation(Education updatedEducation, CancellationToken cancellationToken = default);
        Task<bool> DeleteEducation(Guid id, CancellationToken cancellationToken = default);
        Task<List<Education>> GetEducationByEmployeeId(Guid employeeId, CancellationToken cancellationToken = default);
    }
}
