using System;
using System.Collections.Generic;

namespace emp.Domain.Data
{
    public class Department
    {
        public Guid Id { get; set; }

        public string DepartmentName { get; set; }

        public string Description { get; set; }

        // Navigation property — one department has many employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
