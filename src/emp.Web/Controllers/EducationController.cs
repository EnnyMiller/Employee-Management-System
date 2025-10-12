using emp.Application.DTOs;
using emp.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Controllers
{
    public class EducationController : Controller
    {
        private readonly IEducationService _educationService;
        private readonly ILogger<EducationController> _logger; //  Added logger

        public EducationController(IEducationService educationService, ILogger<EducationController> logger) //  Inject logger
        {
            _educationService = educationService;
            _logger = logger;
        }

        // GET: Education
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all educations...");

            var result = await _educationService.GetAllEducations();
            if (!result.Successful)
            {
                _logger.LogError("Failed to fetch educations. Reason: {Message}", result.Message);
                ViewBag.Message = result.Message;
                return View(new List<EducationDTO>());
            }

            _logger.LogInformation("Fetched {Count} education records", result.Data?.Count() ?? 0);
            return View(result.Data);
        }

        // GET: Education/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            _logger.LogInformation("Fetching details for EducationId={EducationId}", id);

            var result = await _educationService.GetEducationById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Education {EducationId} not found. Reason: {Message}", id, result.Message);
                return NotFound(result.Message);
            }

            _logger.LogInformation("Successfully fetched details for EducationId={EducationId}", id);
            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create(Guid employeeId)
        {
            _logger.LogInformation("Accessed Create Education page for EmployeeId={EmployeeId}", employeeId);

            var dto = new CreateEducationDTO
            {
                EmployeeId = employeeId
            };
            return View(dto);
        }

        // POST: Education/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEducationDTO dto)
        {
            _logger.LogInformation("Attempting to create education record for EmployeeId={EmployeeId}, School={School}", dto.EmployeeId, dto.SchoolName);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while creating education record for EmployeeId={EmployeeId}", dto.EmployeeId);
                return View(dto);
            }

            var result = await _educationService.CreateEducation(dto);
            if (result.Successful)
            {
                _logger.LogInformation("Successfully created education record for EmployeeId={EmployeeId}", dto.EmployeeId);
                return RedirectToAction("Details", "Employee", new { id = dto.EmployeeId });
            }

            _logger.LogError("Failed to create education record for EmployeeId={EmployeeId}. Reason: {Message}", dto.EmployeeId, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        // GET: Education/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            _logger.LogInformation("Accessing edit page for EducationId={EducationId}", id);

            var result = await _educationService.GetEducationById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Edit request failed. Education {EducationId} not found", id);
                return NotFound(result.Message);
            }

            var dto = new CreateEducationDTO
            {
                SchoolName = result.Data.SchoolName,
                Degree = result.Data.Degree,
                FieldOfStudy = result.Data.FieldOfStudy,
                Grade = result.Data.Grade,
                EmployeeId = result.Data.EmployeeId
            };

            return View(dto);
        }

        // POST: Education/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreateEducationDTO dto)
        {
            _logger.LogInformation("Attempting to update EducationId={EducationId}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while updating EducationId={EducationId}", id);
                return View(dto);
            }

            var result = await _educationService.UpdateEducation(id, dto);
            if (result.Successful)
            {
                _logger.LogInformation("Successfully updated EducationId={EducationId}", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to update EducationId={EducationId}. Reason: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return View(dto);
        }

        // GET: Education/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Accessing delete confirmation for EducationId={EducationId}", id);

            var result = await _educationService.GetEducationById(id);
            if (!result.Successful)
            {
                _logger.LogWarning("Delete request failed. Education {EducationId} not found", id);
                return NotFound(result.Message);
            }

            return View(result.Data);
        }

        // POST: Education/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            _logger.LogInformation("Attempting to delete EducationId={EducationId}", id);

            var result = await _educationService.DeleteEducation(id); 
            if (result.Successful)
            {
                _logger.LogInformation("Successfully deleted EducationId={EducationId}", id);
                return RedirectToAction(nameof(GetAll));
            }

            _logger.LogError("Failed to delete EducationId={EducationId}. Reason: {Message}", id, result.Message);
            ViewBag.Message = result.Message;
            return RedirectToAction(nameof(GetAll));
        }

        public async Task<IActionResult> GetEducationByEmployeeId(Guid employeeId)
        {
            _logger.LogInformation("Fetching education records for EmployeeId={EmployeeId}", employeeId);

            var result = await _educationService.GetEducationByEmployeeId(employeeId);
            if (!result.Successful)
            {
                _logger.LogWarning("No education records found for EmployeeId={EmployeeId}. Reason: {Message}", employeeId, result.Message);
                ViewBag.Message = result.Message;
                return View(new List<EducationDTO>());
            }

            _logger.LogInformation("Fetched {Count} education records for EmployeeId={EmployeeId}", result.Data?.Count() ?? 0, employeeId);
            return View(result.Data);
        }
    }
}
