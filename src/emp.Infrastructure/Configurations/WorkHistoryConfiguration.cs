using emp.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace emp.Infrastructure.Configurations
{
    public class WorkHistoryConfiguration : IEntityTypeConfiguration<WorkHistory>
    {
        public void Configure(EntityTypeBuilder<WorkHistory> builder)
        {
            // Table name
            builder.ToTable("WorkHistories");

            // Primary key
            builder.HasKey(w => w.Id);

            // Company Name - required
            builder.Property(w => w.CompanyName)
                .HasMaxLength(200)
                .IsRequired();

            // Position/Job Title - required
            builder.Property(w => w.JobTitle)
                .HasMaxLength(150)
                .IsRequired();

            // Start Date - required
            builder.Property(w => w.StartDate)
                .IsRequired();

            // End Date (nullable if still working)
            builder.Property(w => w.EndDate)
                .IsRequired(false);

            // Description (optional, long text allowed)
            builder.Property(w => w.Responsibilities)
                .HasMaxLength(1000);

            // Relationship with Employee
            builder.HasOne(w => w.Employee)
                .WithMany(emp => emp.WorkHistories)
                .HasForeignKey(w => w.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
