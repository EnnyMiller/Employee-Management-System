using Emp.DTOs;
using Emp.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Emp.Controllers
{
    public class WorkHistoryController : Controller
    {
        private readonly IWorkHistoryService _workHistoryService;
        private readonly ILogger<WorkHistoryController> _logger;

        public WorkHistoryController(IWorkHistoryService workHistoryService, ILogger<WorkHistoryController> logger)
        {
            _workHistoryService = workHistoryService;
            _logger = logger;
        }

        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all work histories...");
            var result = await _workHistoryService.GetAllWorkHistories();
            if (!result.Successful)
            {
                _logger.LogWarning("Failed to fetch work histories: {Message}", result.Message);
                ViewBag.Message = result.Message;
                return View(new List<WorkHistoryDTO>());
            }
            return View(result.Data);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            _logger.LogInformation("Fetching work history details for {WorkHistoryId}", id);
            var result = await _workHistoryService.GetWorkHistoryById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Work history {WorkHistoryId} not found: {Message}", id, result.Message);
                return NotFound(result.Message);
            }
            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create(Guid employeeId)
        {
            _logger.LogInformation("Opening work history creation form for Employee {EmployeeId}", employeeId);
            var dto = new CreateWorkHistoryDTO { EmployeeId = employeeId };
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWorkHistoryDTO dto)
        {
            _logger.LogInformation("Creating new work history for Employee {EmployeeId}", dto.EmployeeId);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Work history creation failed due to invalid model state for Employee {EmployeeId}", dto.EmployeeId);
                return View(dto);
            }

            var result = await _workHistoryService.CreateWorkHistory(dto);
            if (result.Successful)
            {
                _logger.LogInformation("Work history created successfully for Employee {EmployeeId}", dto.EmployeeId);
                return RedirectToAction("Details", "Employee", new { id = dto.EmployeeId });
            }

            _logger.LogError("Failed to create work history for Employee {EmployeeId}: {Message}", dto.EmployeeId, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            _logger.LogInformation("Opening edit form for WorkHistory {WorkHistoryId}", id);
            var result = await _workHistoryService.GetWorkHistoryById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Work history {WorkHistoryId} not found for editing.", id);
                return NotFound(result.Message);
            }

            var dto = new CreateWorkHistoryDTO
            {
                CompanyName = result.Data.CompanyName,
                StartDate = result.Data.StartDate,
                EndDate = result.Data.EndDate,
                JobTitle = result.Data.JobTitle,
                Responsibilities = result.Data.Responsibilities,
                EmployeeId = result.Data.EmployeeId
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreateWorkHistoryDTO dto)
        {
            _logger.LogInformation("Updating WorkHistory {WorkHistoryId}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Work history update failed due to invalid model state for WorkHistory {WorkHistoryId}", id);
                return View(dto);
            }

            var result = await _workHistoryService.UpdateWorkHistory(id, dto);
            if (result.Successful)
            {
                _logger.LogInformation("Work history {WorkHistoryId} updated successfully.", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to update WorkHistory {WorkHistoryId}: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Opening delete confirmation for WorkHistory {WorkHistoryId}", id);
            var result = await _workHistoryService.GetWorkHistoryById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("WorkHistory {WorkHistoryId} not found for deletion.", id);
                return NotFound(result.Message);
            }
            return View(result.Data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            _logger.LogInformation("Deleting WorkHistory {WorkHistoryId}", id);
            var result = await _workHistoryService.DeleteWorkHistory(id);
            if (result.Successful)
            {
                _logger.LogInformation("WorkHistory {WorkHistoryId} deleted successfully.", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to delete WorkHistory {WorkHistoryId}: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return RedirectToAction(nameof(GetAll));
        }

        public async Task<IActionResult> GetWorkHistoryByEmployeeId(Guid employeeId)
        {
            _logger.LogInformation("Fetching work histories for Employee {EmployeeId}", employeeId);
            var result = await _workHistoryService.GetWorkHistoryByEmployeeId(employeeId);
            if (!result.Successful)
            {
                _logger.LogWarning("No work histories found for Employee {EmployeeId}: {Message}", employeeId, result.Message);
                ViewBag.Message = result.Message;
                return View(new List<WorkHistoryDTO>());
            }
            return View(result.Data);
        }
    }
}
