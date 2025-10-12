using emp.Application.DTOs;
using emp.Application.Interface.Repositories;
using emp.Application.Interface.Services;
using emp.Domain.Data;


namespace emp.Application.Service
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<BaseResponse<List<DepartmentDTO>>> GetAllDepartments(CancellationToken cancellationToken = default)
        {
            var departments = await _departmentRepository.GetAllDepartments(cancellationToken);

            var dtoList = departments.Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.DepartmentName,
                Description = d.Description
            }).ToList();

            return new BaseResponse<List<DepartmentDTO>>
            {
                Successful = true,
                Message = "Departments retrieved successfully",
                Data = dtoList
            };
        }

        public async Task<BaseResponse<DepartmentDTO>> GetDepartmentById(Guid id, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.GetDepartmentById(id, cancellationToken);

            if (department == null)
            {
                return new BaseResponse<DepartmentDTO>
                {
                    Successful = false,
                    Message = "Department not found"
                };
            }

            var dto = new DepartmentDTO
            {
                Id = department.Id,
                Name = department.DepartmentName,
                Description = department.Description
            };

            return new BaseResponse<DepartmentDTO>
            {
                Successful = true,
                Data = dto
            };
        }

        public async Task<BaseResponse<DepartmentDTO>> CreateDepartment(CreateDepartmentDTO dto, CancellationToken cancellationToken = default)
        {
            var department = new Department
            {
                Id = Guid.NewGuid(),
                DepartmentName = dto.Name,
                Description = dto.Description
            };

            var created = await _departmentRepository.CreateDepartment(department, cancellationToken);
            if (!created)
            {
                return new BaseResponse<DepartmentDTO>
                {
                    Successful = false,
                    Message = "Failed to create department"
                };
            }

            return new BaseResponse<DepartmentDTO>
            {
                Successful = true,
                Data = new DepartmentDTO
                {
                    Id = department.Id,
                    Name = department.DepartmentName,
                    Description = department.Description
                }
            };
        }

        public async Task<BaseResponse<DepartmentDTO>> UpdateDepartment(Guid id, CreateDepartmentDTO dto, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.GetDepartmentById(id, cancellationToken);
            if (department == null)
            {
                return new BaseResponse<DepartmentDTO>
                {
                    Successful = false,
                    Message = "Department not found"
                };
            }

            department.DepartmentName = dto.Name;
            department.Description = dto.Description;

            var updated = await _departmentRepository.UpdateDepartment(department, cancellationToken);

            return new BaseResponse<DepartmentDTO>
            {
                Successful = updated != null,
                Data = updated != null ? new DepartmentDTO
                {
                    Id = updated.Id,
                    Name = updated.DepartmentName,
                    Description = updated.Description
                } : null,
                Message = updated != null ? "Department updated successfully" : "Failed to update department"
            };
        }

        public async Task<BaseResponse<bool>> DeleteDepartment(Guid id, CancellationToken cancellationToken = default)
        {
            var deleted = await _departmentRepository.DeleteDepartment(id, cancellationToken);

            return new BaseResponse<bool>
            {
                Successful = deleted,
                Data = deleted,
                Message = deleted ? "Department deleted successfully" : "Failed to delete department"
            };
        }
    }
}
