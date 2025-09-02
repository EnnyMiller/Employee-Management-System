namespace Emp.DTOs
{
    public class CreateEducationDTO
    {
        public string SchoolName { get; set; }
        public DegreeType Degree { get; set; }
        public string FieldOfStudy { get; set; }
        public string Grade { get; set; }
        public Guid EmployeeId { get; set; }
    }
}