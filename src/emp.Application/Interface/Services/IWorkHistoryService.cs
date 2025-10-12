using emp.Application.DTOs;

namespace emp.Application.Interface.Services
{
    public interface IWorkHistoryService
    {
        Task<BaseResponse<Guid>> CreateWorkHistory(CreateWorkHistoryDTO workHistory);
        Task<BaseResponse<WorkHistoryDTO>> GetWorkHistoryById(Guid id);
        Task<BaseResponse<List<WorkHistoryDTO>>> GetAllWorkHistories();
        Task<BaseResponse<WorkHistoryDTO>> UpdateWorkHistory(Guid id, CreateWorkHistoryDTO workHistory);
        Task<BaseResponse<WorkHistoryDTO>> DeleteWorkHistory(Guid id);
        Task<BaseResponse<List<WorkHistoryDTO>>> GetWorkHistoryByEmployeeId(Guid employeeId);
    }
}
