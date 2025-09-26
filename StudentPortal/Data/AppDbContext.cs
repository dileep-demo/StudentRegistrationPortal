using Microsoft.EntityFrameworkCore;





namespace StudentPortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //  DbSet declarations
        public DbSet<StudentModel> Students { get; set; }
        public DbSet<CourseModel> Courses { get; set; }
        public DbSet<CourseScheduleModel> CourseSchedules { get; set; }
        public DbSet<StudentCourseModel> StudentCourses { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //  Apply Fluent API configurations
            modelBuilder.ApplyConfiguration(new StudentModelConfiguration());
            modelBuilder.ApplyConfiguration(new CourseModelConfiguration());
            modelBuilder.ApplyConfiguration(new CourseScheduleModelConfiguration());
            modelBuilder.ApplyConfiguration(new StudentCourseModelConfiguration());
        }
    }
}
