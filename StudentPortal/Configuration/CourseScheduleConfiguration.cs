using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CourseScheduleModelConfiguration : IEntityTypeConfiguration<CourseScheduleModel>
{
    public void Configure(EntityTypeBuilder<CourseScheduleModel> builder)
    {
        builder.HasKey(cs => cs.CourseScheduleId);

        builder.Property(cs => cs.FromDate)
               .IsRequired();

        builder.Property(cs => cs.ToDate)
               .IsRequired();

        builder.Property(cs => cs.FromTime)
               .IsRequired();

        builder.Property(cs => cs.ToTime)
               .IsRequired();

        builder.HasOne(cs => cs.Course)
               .WithMany(c => c.CourseSchedules)
               .HasForeignKey(cs => cs.CourseId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}