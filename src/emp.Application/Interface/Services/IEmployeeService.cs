using emp.Application.DTOs;
using emp.Domain.Data;


namespace emp.Application.Interface.Services;

public interface IEmployeeService
{
    Task<BaseResponse<Guid>> CreateEmployee(CreateEmployeeDTO employee);

    Task<BaseResponse<EmployeeDTO>> GetEmployeeById(Guid Id);

    Task<BaseResponse<List<EmployeeDTO>>> GetAllEmployee();

    Task<BaseResponse<EmployeeDTO>> UpdateEmployee(Guid Id, CreateEmployeeDTO employee);

    Task<BaseResponse<EmployeeDTO>> DeleteEmployee(Guid Id);
    Task<BaseResponse<List<DepartmentDTO>>> GetAllDepartments();
}