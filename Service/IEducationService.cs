using Emp.DTOs;
using Emp.Data;

namespace Emp.Service
{
    public interface IEducationService
    {
        Task<BaseResponse<Guid>> CreateEducation(CreateEducationDTO education);
        Task<BaseResponse<EducationDTO>> GetEducationById(Guid id);
        Task<BaseResponse<List<EducationDTO>>> GetAllEducations();
        Task<BaseResponse<EducationDTO>> UpdateEducation(Guid id, CreateEducationDTO education);
        Task<BaseResponse<EducationDTO>> DeleteEducation(Guid id);
        Task<BaseResponse<List<EducationDTO>>> GetEducationByEmployeeId(Guid employeeId);
    }
}
