using emp.Application.DTOs;
using emp.Application.Interface.Services;
using Emp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace Emp.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IEducationService _educationService;
    private readonly IWorkHistoryService _workHistoryService;
    private readonly ILogger<EmployeeController> _logger; //  Added logger

    public EmployeeController(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IEducationService educationService,
        IWorkHistoryService workHistoryService,
        ILogger<EmployeeController> logger) //  Inject logger
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _educationService = educationService;
        _workHistoryService = workHistoryService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? departmentId)
    {
        _logger.LogInformation("Accessed Create Employee page with DepartmentId={DepartmentId}", departmentId);

        var response = await _departmentService.GetAllDepartments();

        ViewBag.Departments = response.Successful && response.Data != null
            ? new SelectList(response.Data, "Id", "Name", departmentId)
            : new SelectList(new List<DepartmentDTO>(), "Id", "Name");

        return View(new CreateEmployeeDTO { DepartmentId = departmentId ?? Guid.Empty });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDTO dto)
    {
        _logger.LogInformation("Attempting to create employee with Name={Name}, DepartmentId={DeptId}", dto.FirstName, dto.DepartmentId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Model state invalid when creating employee {Name}", dto.FirstName);

            var deptResponse = await _departmentService.GetAllDepartments();
            ViewBag.Departments = deptResponse.Successful && deptResponse.Data != null
                ? new SelectList(deptResponse.Data, "Id", "Name", dto.DepartmentId) 
                : new SelectList(new List<DepartmentDTO>(), "Id", "Name");

            return View(dto);
        }

        var response = await _employeeService.CreateEmployee(dto);
        if (!response.Successful)
        {
            _logger.LogError("Failed to create employee {Name}. Reason: {Message}", dto.FirstName, response.Message);

            var deptResponse = await _departmentService.GetAllDepartments();
            ViewBag.Departments = deptResponse.Successful && deptResponse.Data != null
                ? new SelectList(deptResponse.Data, "Id", "Name", dto.DepartmentId)
                : new SelectList(new List<DepartmentDTO>(), "Id", "Name");

            return View(dto);
        }

        _logger.LogInformation("Successfully created employee {Name}", dto.FirstName);
        return RedirectToAction("GetAll");
    }

    public async Task<IActionResult> Details(Guid id)
    {
        _logger.LogInformation("Fetching details for EmployeeId={EmployeeId}", id);

        var employeeResponse = await _employeeService.GetEmployeeById(id);
        if (!employeeResponse.Successful)
        {
            _logger.LogWarning("Employee {EmployeeId} not found. Reason: {Message}", id, employeeResponse.Message);
            return NotFound(employeeResponse.Message);
        }

        var educationResponse = await _educationService.GetEducationByEmployeeId(id);
        var workHistoryResponse = await _workHistoryService.GetWorkHistoryByEmployeeId(id);

        var viewModel = new EmployeeDetailsVM
        {
            Employee = employeeResponse.Data,
            Educations = educationResponse.Successful && educationResponse.Data != null
                ? educationResponse.Data
                : new List<EducationDTO>(),
            WorkHistories = workHistoryResponse.Successful && workHistoryResponse.Data != null
                ? workHistoryResponse.Data
                : new List<WorkHistoryDTO>()
        };

        _logger.LogInformation("Successfully fetched details for EmployeeId={EmployeeId}", id);
        return View(viewModel);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> UpdateEmployee([FromRoute] Guid id)
    {
        _logger.LogInformation("Accessing edit page for EmployeeId={EmployeeId}", id);

        var response = await _employeeService.GetEmployeeById(id);
        if (!response.Successful)
        {
            _logger.LogWarning("Edit request failed. Employee {EmployeeId} not found", id);
            return NotFound(response.Message);
        }

        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateEmployee(Guid id, CreateEmployeeDTO employee)
    {
        _logger.LogInformation("Attempting to update EmployeeId={EmployeeId}", id);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Model state invalid while updating EmployeeId={EmployeeId}", id);
            return View("Edit", employee);
        }

        var response = await _employeeService.UpdateEmployee(id, employee);
        if (response.Successful)
        {
            _logger.LogInformation("Successfully updated EmployeeId={EmployeeId}", id);
            return RedirectToAction("GetAll");
        }

        _logger.LogError("Failed to update EmployeeId={EmployeeId}. Reason: {Message}", id, response.Message);
        ModelState.AddModelError("", response.Message);
        return View("Edit", employee);
    }

    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all employees");

        var response = await _employeeService.GetAllEmployee();
        if (!response.Successful)
        {
            _logger.LogError("Failed to fetch employees. Reason: {Message}", response.Message);
            return View("Error", response.Message);
        }

        _logger.LogInformation("Fetched {Count} employees", response.Data?.Count() ?? 0);
        return View(response.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Attempting to delete EmployeeId={EmployeeId}", id);

        var response = await _employeeService.DeleteEmployee(id);
        if (response.Successful)
        {
            _logger.LogInformation("Successfully deleted EmployeeId={EmployeeId}", id);
            return RedirectToAction("Create");
        }

        _logger.LogError("Failed to delete EmployeeId={EmployeeId}. Reason: {Message}", id, response.Message);
        TempData["Error"] = response.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Privacy()
    {
        _logger.LogInformation("Privacy page accessed");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogError("Error occurred. RequestId={RequestId}", requestId);

        return View(new ErrorViewModel { RequestId = requestId });
    }
}
