using emp.Application.DTOs;
using emp.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace emp.Api
{

    [Route("[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger; // ✅ Added logger

        public DepartmentController(IDepartmentService departmentService, ILogger<DepartmentController> logger) //  Inject logger
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        // GET: Department
        [HttpGet("get-all-department")]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all departments...");

            var result = await _departmentService.GetAllDepartments();
            return Ok(result);
        }

        // GET: Department/Details/{id}
        [HttpGet("get-department")]
        public async Task<IActionResult> Details(Guid id)
        {
            _logger.LogInformation("Fetching details for DepartmentId={DepartmentId}", id);

            var result = await _departmentService.GetDepartmentById(id);
            return Ok(result);
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDepartmentDTO dto)
        {
            var result = await _departmentService.CreateDepartment(dto);
            return Ok(result);
        }

        

        // POST: Department/Edit/{id}
        [HttpPatch]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CreateDepartmentDTO dto)
        {
            var result = await _departmentService.UpdateDepartment(id, dto);
            return Ok(dto);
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

            return Ok(result.Data);
        }

        // POST: Department/Delete/{id}
        [HttpDelete("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            _logger.LogInformation("Attempting to delete DepartmentId={DepartmentId}", id);

            var result = await _departmentService.DeleteDepartment(id);
            return Ok(result);
        }
    }
}
