using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


public class StudentCourseModelConfiguration : IEntityTypeConfiguration<StudentCourseModel>
{
    public void Configure(EntityTypeBuilder<StudentCourseModel> builder)
    {
        builder.HasKey(sc => sc.StudentCourseId);

       

        builder.HasOne(sc => sc.Student)
               .WithMany(s => s.StudentCourses)
               .HasForeignKey(sc => sc.StudentId);

        builder.HasOne(sc => sc.Course)
               .WithMany(c => c.StudentCourses)
               .HasForeignKey(sc => sc.CourseId);
    }
}
