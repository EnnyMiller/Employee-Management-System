namespace emp.Application.DTOs
{
    public class EmployeeDTO
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Position { get; set; }

        public string OtherName { get; set; }
        public string DepartmentName { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
    }

    
}