using emp.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace emp.Infrastructure.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.FirstName).HasMaxLength(150);
            builder.Property(e => e.LastName).HasMaxLength(150);
            builder.Property(e => e.OtherName).HasMaxLength(150);
            builder.Property(e => e.Age);
            builder.Property(e => e.PhoneNumber).HasMaxLength(150);
            builder.Property(e => e.Email).HasMaxLength(150);
            builder.Property(e => e.Position).HasMaxLength(150);
            builder.Property(e => e.Salary).HasColumnType("money");

            builder.HasOne(e => e.Department)
           .WithMany(d => d.Employees)
           .HasForeignKey(e => e.DepartmentId);
        }
    }    
    
}
