using emp.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace emp.Infrastructure.Configurations
{
    public class EducationConfiguration : IEntityTypeConfiguration<Education>
    {
        public void Configure(EntityTypeBuilder<Education> builder)
        {
            // Table name
            builder.ToTable("Educations");

            // Primary key
            builder.HasKey(e => e.Id);

            // School Name - required
            builder.Property(e => e.SchoolName)
                .HasMaxLength(200)
                .IsRequired();

            // Degree - Enum (store as int)
            builder.Property(e => e.Degree)
                .HasConversion<int>() // Store enum as int
                .IsRequired();

            // Field Of Study
            builder.Property(e => e.FieldOfStudy)
                .HasMaxLength(150)
                .IsRequired();

            // Grade
            builder.Property(e => e.Grade)
                .HasMaxLength(50);

            // Relationship with Employee
            builder.HasOne(e => e.Employee)
                .WithMany(emp => emp.Educations)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
