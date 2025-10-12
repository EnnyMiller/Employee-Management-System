namespace emp.Application.DTOs
{
    public class CreateWorkHistoryDTO
    {
        public Guid EmployeeId { get; set; }
        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Responsibilities { get; set; }
    }
}
