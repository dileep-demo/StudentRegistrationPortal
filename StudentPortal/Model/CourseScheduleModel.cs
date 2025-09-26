using System.ComponentModel.DataAnnotations;

public class CourseScheduleModel
{
    public int CourseScheduleId { get; set; }

    [Required]
    public DateTime FromDate { get; set; }

    [Required]
    public DateTime ToDate { get; set; }

    [Required]
    public TimeSpan FromTime { get; set; }

    [Required]
    public TimeSpan ToTime { get; set; }

    public int CourseId { get; set; }
    public CourseModel Course { get; set; }
}