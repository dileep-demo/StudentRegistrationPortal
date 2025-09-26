using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

public class CourseModel
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Course Name is required.")]
    public string CourseName { get; set; }

    public string Description { get; set; }

    [Required(ErrorMessage = "No of Days is required.")]
    [Range(1, 7, ErrorMessage = "Please enter a valid number of days (1–7).")]
    public int NoOfDays { get; set; }

    // Removed FromDate, FromTime, ToDate, ToTime

    public ICollection<CourseScheduleModel> CourseSchedules { get; set; } = new List<CourseScheduleModel>();
    public ICollection<StudentCourseModel> StudentCourses { get; set; } = new List<StudentCourseModel>();

    public bool IsSelected { get; set; } = false;
}