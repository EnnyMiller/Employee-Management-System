using System.ComponentModel.DataAnnotations;

namespace emp.Application.DTOs
{
    public class CreateDepartmentDTO
    {
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters")]
        public string Description { get; set; }
    }
}
