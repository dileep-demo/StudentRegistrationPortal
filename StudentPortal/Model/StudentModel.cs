using System.ComponentModel.DataAnnotations;

public class StudentModel
{
    public int StudentId { get; set; }

    [Required]
    public string UserName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    public string UserRole { get; set; } = "user";

    public ICollection<StudentCourseModel> StudentCourses { get; set; }





}
