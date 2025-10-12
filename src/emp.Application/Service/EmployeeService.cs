using emp.Application.DTOs;
using emp.Application.Interface.Repositories;
using emp.Application.Interface.Services;
using emp.Domain.Data;


namespace emp.Application.Service;

public class EmployeeService(IEmployeeRepository _employeeRepository, IDepartmentRepository departmentRepository) : IEmployeeService
{
    public async Task<BaseResponse<Guid>> CreateEmployee(CreateEmployeeDTO employee)
    {
        var checkEmployee = await _employeeRepository.GetEmail(employee.Email);

        if (checkEmployee != null)
        {
            return new BaseResponse<Guid>
            {
                Successful = false,
                Message = "Employee already exist",
                Data = Guid.Empty

            };
        }
        var CreateEmployee = new Employee
        {
            Email = employee.Email,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            PhoneNumber = employee.PhoneNumber,
            Position = employee.Position,
            OtherName = employee.OtherName,
            Salary = employee.Salary,
            Age = employee.Age,
            DepartmentId = employee.DepartmentId


        };
        var result = await _employeeRepository.CreateEmployee(CreateEmployee);
        if (result)
        {
            return new BaseResponse<Guid>
            {
                Successful = true,
                Message = "Employee created Successfully",
                Data = CreateEmployee.Id
            };
        }
        return new BaseResponse<Guid>
        {
            Successful = false,
            Message = "Failed to create Employee",
        };
    }

    public async Task<BaseResponse<EmployeeDTO>> GetEmployeeById(Guid Id)
    {
        var employee = await _employeeRepository.GetEmployeeById(Id);
        if (employee == null)
        {
            return new BaseResponse<EmployeeDTO>
            {
                Successful = false,
                Message = "User not found"
            };
        }
        var employeeDto = new EmployeeDTO
        {
            Id = employee.Id,
            Email = employee.Email,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            PhoneNumber = employee.PhoneNumber,
            Position = employee.Position,
            OtherName = employee.OtherName,
            Salary = employee.Salary,
            Age = employee.Age,
            DepartmentName = employee.Department.DepartmentName,
        };
        return new BaseResponse<EmployeeDTO>
        {
            Successful = true,
            Message = "Employee retrived succesfully",
            Data = employeeDto
        };

    }
    public async Task<BaseResponse<List<EmployeeDTO>>> GetAllEmployee()
    {
        var employees = await _employeeRepository.GetAllEmployee();
        if (employees == null || !employees.Any())
        {
            return new BaseResponse<List<EmployeeDTO>>
            {
                Successful = false,
                Message = "User not found"
            };
        }
        var employeeDto = employees.Select(e => new EmployeeDTO
        {
            Id = e.Id,
            Email = e.Email,
            FirstName = e.FirstName,
            LastName = e.LastName,
            PhoneNumber = e.PhoneNumber,
            Position = e.Position,
            OtherName = e.OtherName,
            Salary = e.Salary,
            Age = e.Age,
            DepartmentName = e.Department.DepartmentName,
        }).ToList();
        return new BaseResponse<List<EmployeeDTO>>
        {
            Successful = true,
            Message = "Employee retrived succesfully",
            Data = employeeDto
        };
    }
    public async Task<BaseResponse<EmployeeDTO>> UpdateEmployee(Guid id, CreateEmployeeDTO employee)
    {
        var updateEmployee = await _employeeRepository.GetEmployeeById(id);
        if (updateEmployee == null)
        {
            return new BaseResponse<EmployeeDTO>
            {
                Successful = false,
                Message = "User not found"
            };
        }
        updateEmployee.FirstName = employee.FirstName;
        updateEmployee.LastName = employee.LastName;
        updateEmployee.Email = employee.Email;
        updateEmployee.PhoneNumber = employee.PhoneNumber;
        updateEmployee.Age = employee.Age;
        updateEmployee.Position = employee.Position;
        updateEmployee.Salary = employee.Salary;
        updateEmployee.OtherName = employee.OtherName;

        return new BaseResponse<EmployeeDTO>
        {
            Successful = true,
            Message = "User updated successfully",
            Data = new EmployeeDTO
            {
                FirstName = updateEmployee.FirstName,
                LastName = updateEmployee.LastName,
                Email = updateEmployee.Email,
                PhoneNumber = updateEmployee.PhoneNumber,
                Age = updateEmployee.Age,
                DepartmentName = updateEmployee.Department.DepartmentName,
                Position = updateEmployee.Position,
                Salary = updateEmployee.Salary,
                OtherName = updateEmployee.OtherName
            }
        };

    }
    public async Task<BaseResponse<EmployeeDTO>> DeleteEmployee(Guid Id)
    {
        var employee = await _employeeRepository.GetEmployeeById(Id);
        if (employee == null)
        {
            return new BaseResponse<EmployeeDTO>
            {
                Successful = false,
                Message = "Employee not found"
            };
        }
        var result = await _employeeRepository.DeleteEmployee(Id);
        if (result)
        {
            return new BaseResponse<EmployeeDTO>
            {
                Successful = true,
                Message = "Employee deleted successfully"
            };
        }
        return new BaseResponse<EmployeeDTO>
        {
            Successful = false,
            Message = "User not deleted"
        };
    }

    public async Task<BaseResponse<List<DepartmentDTO>>> GetAllDepartments()
    {
        var departments = await departmentRepository.GetAllDepartments();

        if (departments == null)
        {
            return new BaseResponse<List<DepartmentDTO>>
            {
                Successful = false,
                Message = "No departments found",
                Data = new List<DepartmentDTO>()
            };
        }

        var departmentDtos = departments.Select(d => new DepartmentDTO
        {
            Id = d.Id,
            Name = d.DepartmentName
        }).ToList();

        return new BaseResponse<List<DepartmentDTO>>
        {
            Successful = true,
            Message = "Departments retrieved successfully",
            Data = departmentDtos
        };

    }
}