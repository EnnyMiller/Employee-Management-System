namespace emp.Domain.Data
{
    public class WorkHistory
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Responsibilities { get; set; } = string.Empty;

        public Employee Employee { get; set; }
    }
}
