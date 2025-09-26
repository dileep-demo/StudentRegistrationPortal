using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentModelConfiguration : IEntityTypeConfiguration<StudentModel>
{
    public void Configure(EntityTypeBuilder<StudentModel> builder)
    {
        // Set the table name
        builder.ToTable("Users");

        builder.HasKey(s => s.StudentId);

        builder.Property(s => s.UserName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Email)
               .IsRequired();

        builder.Property(s => s.Password)
               .HasMaxLength(256)
               .IsRequired();

        builder.HasMany(s => s.StudentCourses)
               .WithOne(sc => sc.Student)
               .HasForeignKey(sc => sc.StudentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
