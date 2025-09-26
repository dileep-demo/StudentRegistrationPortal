


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class StudentCourseModel
{
    [Key]
    public int StudentCourseId { get; set; }
    [Required]
    public int StudentId { get; set; }

   

    [ForeignKey(nameof(Course))]
    public int CourseId { get; set; }
    public CourseModel Course { get; set; }

    public StudentModel Student { get; set; }



}
