using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CourseModelConfiguration : IEntityTypeConfiguration<CourseModel>
{
    public void Configure(EntityTypeBuilder<CourseModel> builder)
    {
        builder.HasKey(c => c.CourseId);

        builder.Property(c => c.CourseName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Description)
               .HasMaxLength(500);

        builder.Property(c => c.NoOfDays)
               .IsRequired();

        // Removed builder.Property(c => c.ToTime) as it does not exist in CourseModel

        builder.HasMany(c => c.CourseSchedules)
               .WithOne(cs => cs.Course)
               .HasForeignKey(cs => cs.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.StudentCourses)
               .WithOne(sc => sc.Course)
               .HasForeignKey(sc => sc.CourseId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}