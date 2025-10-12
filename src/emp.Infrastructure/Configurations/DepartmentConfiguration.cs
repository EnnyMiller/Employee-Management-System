using emp.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace emp.Infrastructure.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            // Table name
            builder.ToTable("Departments");

            // Primary key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.DepartmentName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Description)
                   .HasMaxLength(250);

            // Relationships
            builder.HasMany(d => d.Employees)
                   .WithOne(e => e.Department)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
