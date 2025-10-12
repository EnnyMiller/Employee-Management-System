using emp.Domain.Enums;
using System;
using System.Runtime.Intrinsics.X86;

namespace emp.Application.DTOs
{
    public class EducationDTO
    {
        public Guid Id { get; set; }

        public string SchoolName { get; set; }

        public DegreeType Degree { get; set; }

        public string FieldOfStudy { get; set; }

        public string Grade { get; set; }
        public Guid EmployeeId { get; set; }

    }
}