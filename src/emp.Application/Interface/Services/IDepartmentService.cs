using emp.Application.DTOs;

namespace emp.Application.Interface.Services
{
    public interface IDepartmentService
    {
        Task<BaseResponse<DepartmentDTO>> CreateDepartment(CreateDepartmentDTO dto, CancellationToken cancellationToken = default);
        Task<BaseResponse<DepartmentDTO>> GetDepartmentById(Guid id, CancellationToken cancellationToken = default);
        Task<BaseResponse<List<DepartmentDTO>>> GetAllDepartments(CancellationToken cancellationToken = default);
        Task<BaseResponse<DepartmentDTO>> UpdateDepartment(Guid id, CreateDepartmentDTO dto, CancellationToken cancellationToken = default);
        Task<BaseResponse<bool>> DeleteDepartment(Guid id, CancellationToken cancellationToken = default);
    }
}
