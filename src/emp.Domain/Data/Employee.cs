namespace emp.Domain.Data
{
    public class Employee
    {

        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Position { get; set; }

        public string OtherName { get; set; }
        public Guid DepartmentId { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public Department Department { get; set; }
        public ICollection<Education> Educations { get; set; } = new List<Education>();
        public ICollection<WorkHistory> WorkHistories { get; set; } = new List<WorkHistory>();

    }
    
}
