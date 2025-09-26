namespace StudentPortal.ViewModels
{
    public class CourseSelectionViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public List<string> Schedule { get; set; }
        public bool IsAlreadySelected { get; set; }
    }

}
