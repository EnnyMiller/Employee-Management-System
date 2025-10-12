namespace emp.Application.DTOs
{
    public class EmployeeDetailsVM
    {
        public EmployeeDTO Employee { get; set; }
        public List<EducationDTO> Educations { get; set; }
        public List<WorkHistoryDTO> WorkHistories { get; set; }

    }
}
