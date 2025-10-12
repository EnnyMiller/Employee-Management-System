using emp.Application.Interface.Repositories;
using emp.Domain.Data;
using emp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace emp.Infrastructure.Repositories
{
    public class EducationRepository(AppDbContext _dbContext) : IEducationRepository
    {
        public async Task<bool> CreateEducation(Education education, CancellationToken cancellationToken = default)
        {
            await _dbContext.AddAsync(education, cancellationToken);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<Education> GetEducationById(Guid id, CancellationToken cancellationToken = default)
        {
            var education = await _dbContext.Educations
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return education;
        }

        public async Task<List<Education>> GetAllEducation(CancellationToken cancellationToken = default)
        {
            var educations = await _dbContext.Educations
                .ToListAsync(cancellationToken);
            return educations;
        }

        public async Task<Education> UpdateEducation(Education updatedEducation, CancellationToken cancellationToken = default)
        {
            _dbContext.Update(updatedEducation);
            if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
            {
                return updatedEducation;
            }
            return updatedEducation;
        }

        public async Task<bool> DeleteEducation(Guid id, CancellationToken cancellationToken = default)
        {
            var education = await _dbContext.Educations
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (education != null)
            {
                _dbContext.Remove(education);
                if (await _dbContext.SaveChangesAsync(cancellationToken) > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<List<Education>> GetEducationByEmployeeId(Guid employeeId, CancellationToken cancellationToken = default)
        {
            var educations = await _dbContext.Educations
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync(cancellationToken);

            return educations;

        }
    }
}
