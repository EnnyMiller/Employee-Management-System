using Emp.DTOs;
using Emp.Data;
using Emp.Repository;

namespace Emp.Service
{
    public class WorkHistoryService(IWorkHistoryRepository _workHistoryRepository) : IWorkHistoryService
    {
        public async Task<BaseResponse<Guid>> CreateWorkHistory(CreateWorkHistoryDTO workHistory)
        {
            var newWorkHistory = new WorkHistory
            {
                EmployeeId = workHistory.EmployeeId,
                CompanyName = workHistory.CompanyName,
                JobTitle = workHistory.JobTitle,
                StartDate = workHistory.StartDate,
                EndDate = workHistory.EndDate,
                Responsibilities = workHistory.Responsibilities
            };

            var result = await _workHistoryRepository.CreateWorkHistory(newWorkHistory);
            if (result)
            {
                return new BaseResponse<Guid>
                {
                    Successful = true,
                    Message = "Work history record created successfully",
                    Data = newWorkHistory.Id
                };
            }

            return new BaseResponse<Guid>
            {
                Successful = false,
                Message = "Failed to create work history record"
            };
        }

        public async Task<BaseResponse<WorkHistoryDTO>> GetWorkHistoryById(Guid id)
        {
            var workHistory = await _workHistoryRepository.GetWorkHistoryById(id);
            if (workHistory == null)
            {
                return new BaseResponse<WorkHistoryDTO>
                {
                    Successful = false,
                    Message = "Work history record not found"
                };
            }

            var dto = new WorkHistoryDTO
            {
                Id = workHistory.Id,
                EmployeeId = workHistory.EmployeeId,
                CompanyName = workHistory.CompanyName,
                JobTitle = workHistory.JobTitle,
                StartDate = workHistory.StartDate,
                EndDate = workHistory.EndDate,
                Responsibilities = workHistory.Responsibilities
            };

            return new BaseResponse<WorkHistoryDTO>
            {
                Successful = true,
                Message = "Work history record retrieved successfully",
                Data = dto
            };
        }

        public async Task<BaseResponse<List<WorkHistoryDTO>>> GetAllWorkHistories()
        {
            var histories = await _workHistoryRepository.GetAllWorkHistories();
            if (histories == null || !histories.Any())
            {
                return new BaseResponse<List<WorkHistoryDTO>>
                {
                    Successful = false,
                    Message = "No work history records found"
                };
            }

            var dtos = histories.Select(h => new WorkHistoryDTO
            {
                Id = h.Id,
                EmployeeId = h.EmployeeId,
                CompanyName = h.CompanyName,
                JobTitle = h.JobTitle,
                StartDate = h.StartDate,
                EndDate = h.EndDate,
                Responsibilities = h.Responsibilities
            }).ToList();

            return new BaseResponse<List<WorkHistoryDTO>>
            {
                Successful = true,
                Message = "Work history records retrieved successfully",
                Data = dtos
            };
        }

        public async Task<BaseResponse<WorkHistoryDTO>> UpdateWorkHistory(Guid id, CreateWorkHistoryDTO workHistory)
        {
            var updateHistory = await _workHistoryRepository.GetWorkHistoryById(id);
            if (updateHistory == null)
            {
                return new BaseResponse<WorkHistoryDTO>
                {
                    Successful = false,
                    Message = "Work history record not found"
                };
            }

            updateHistory.CompanyName = workHistory.CompanyName;
            updateHistory.JobTitle = workHistory.JobTitle;
            updateHistory.StartDate = workHistory.StartDate;
            updateHistory.EndDate = workHistory.EndDate;
            updateHistory.Responsibilities = workHistory.Responsibilities;

            var updated = await _workHistoryRepository.UpdateWorkHistory(updateHistory);

            return new BaseResponse<WorkHistoryDTO>
            {
                Successful = true,
                Message = "Work history record updated successfully",
                Data = new WorkHistoryDTO
                {
                    Id = updated.Id,
                    EmployeeId = updated.EmployeeId,
                    CompanyName = updated.CompanyName,
                    JobTitle = updated.JobTitle,
                    StartDate = updated.StartDate,
                    EndDate = updated.EndDate,
                    Responsibilities = updated.Responsibilities
                }
            };
        }

        public async Task<BaseResponse<WorkHistoryDTO>> DeleteWorkHistory(Guid id)
        {
            var workHistory = await _workHistoryRepository.GetWorkHistoryById(id);
            if (workHistory == null)
            {
                return new BaseResponse<WorkHistoryDTO>
                {
                    Successful = false,
                    Message = "Work history record not found"
                };
            }

            var result = await _workHistoryRepository.DeleteWorkHistory(id);
            if (result)
            {
                return new BaseResponse<WorkHistoryDTO>
                {
                    Successful = true,
                    Message = "Work history record deleted successfully"
                };
            }

            return new BaseResponse<WorkHistoryDTO>
            {
                Successful = false,
                Message = "Failed to delete work history record"
            };
        }

        public async Task<BaseResponse<List<WorkHistoryDTO>>> GetWorkHistoryByEmployeeId(Guid employeeId)
        {
            var histories = await _workHistoryRepository.GetWorkHistoryByEmployeeId(employeeId);
            if (histories == null || !histories.Any())
            {
                return new BaseResponse<List<WorkHistoryDTO>>
                {
                    Successful = false,
                    Message = "No work history records found for this employee"
                };
            }

            var dtos = histories.Select(h => new WorkHistoryDTO
            {
                Id = h.Id,
                EmployeeId = h.EmployeeId,
                CompanyName = h.CompanyName,
                JobTitle = h.JobTitle,
                StartDate = h.StartDate,
                EndDate = h.EndDate,
                Responsibilities = h.Responsibilities
            }).ToList();

            return new BaseResponse<List<WorkHistoryDTO>>
            {
                Successful = true,
                Message = "Work history records retrieved successfully",
                Data = dtos
            };
        }
    }
}
