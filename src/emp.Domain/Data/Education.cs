using emp.Domain.Enums;

namespace emp.Domain.Data
{
    public class Education
    {
        public Guid Id { get; set; }

        public string SchoolName { get; set; }

        public DegreeType Degree { get; set; }  

        public string FieldOfStudy { get; set; }

        public string Grade { get; set; }

        public Guid EmployeeId { get; set; }

        public Employee Employee { get; set; }
    }
}