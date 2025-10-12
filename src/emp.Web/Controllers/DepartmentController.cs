using emp.Application.DTOs;
using emp.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger; // ✅ Added logger

        public DepartmentController(IDepartmentService departmentService, ILogger<DepartmentController> logger) //  Inject logger
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        // GET: Department
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all departments...");

            var result = await _departmentService.GetAllDepartments();
            if (!result.Successful)
            {
                _logger.LogError("Failed to fetch departments. Reason: {Message}", result.Message);
                ViewBag.Message = result.Message;
                return View(new List<DepartmentDTO>());
            }

            _logger.LogInformation("Successfully fetched {Count} departments", result.Data?.Count() ?? 0);
            return View(result.Data);
        }

        // GET: Department/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            _logger.LogInformation("Fetching details for DepartmentId={DepartmentId}", id);

            var result = await _departmentService.GetDepartmentById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Department {DepartmentId} not found. Reason: {Message}", id, result.Message);
                return NotFound(result.Message);
            }

            _logger.LogInformation("Successfully fetched details for DepartmentId={DepartmentId}", id);
            return View(result.Data);
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            _logger.LogInformation("Accessed Create Department page");
            return View();
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDepartmentDTO dto)
        {
            _logger.LogInformation("Attempting to create department with Name={Name}", dto.Name);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while creating department {Name}", dto.Name);
                return View(dto);
            }

            var result = await _departmentService.CreateDepartment(dto);
            if (result.Successful)
            {
                _logger.LogInformation("Successfully created department {Name}", dto.Name);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to create department {Name}. Reason: {Message}", dto.Name, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        // GET: Department/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            _logger.LogInformation("Accessing edit page for DepartmentId={DepartmentId}", id);

            var result = await _departmentService.GetDepartmentById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Edit request failed. Department {DepartmentId} not found", id);
                return NotFound(result.Message);
            }

            var dto = new CreateDepartmentDTO
            {
                Name = result.Data.Name,
                Description = result.Data.Description
            };

            return View(dto);
        }

        // POST: Department/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreateDepartmentDTO dto)
        {
            _logger.LogInformation("Attempting to update DepartmentId={DepartmentId}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while updating DepartmentId={DepartmentId}", id);
                return View(dto);
            }

            var result = await _departmentService.UpdateDepartment(id, dto);
            if (result.Successful)
            {
                _logger.LogInformation("Successfully updated DepartmentId={DepartmentId}", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to update DepartmentId={DepartmentId}. Reason: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        // GET: Department/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Accessing delete confirmation for DepartmentId={DepartmentId}", id);

            var result = await _departmentService.GetDepartmentById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Delete request failed. Department {DepartmentId} not found", id);
                return NotFound(result.Message);
            }

            return View(result.Data);
        }

        // POST: Department/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            _logger.LogInformation("Attempting to delete DepartmentId={DepartmentId}", id);

            var result = await _departmentService.DeleteDepartment(id);
            if (result.Successful)
            {
                _logger.LogInformation("Successfully deleted DepartmentId={DepartmentId}", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to delete DepartmentId={DepartmentId}. Reason: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return RedirectToAction(nameof(GetAll));
        }
    }
}
