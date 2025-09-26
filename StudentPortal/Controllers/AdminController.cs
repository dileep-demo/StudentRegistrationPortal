using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;

namespace StudentPortal.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: View All Courses
        public IActionResult Index()
        {
            try
            {
                var courses = _context.Courses
                    .Include(c => c.CourseSchedules)
                    .Include(c => c.StudentCourses)
                        .ThenInclude(sc => sc.Student)
                    .ToList();

                if (courses == null || !courses.Any())
                {
                    TempData["Warning"] = "No courses found in the system.";
                    return View(new List<CourseModel>());
                }

                return View(courses);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An unexpected error occurred: {ex.Message}";
                return View(new List<CourseModel>());
            }
        }

        // GET: Course Creation Form
        public IActionResult CreateCourse()
        {
            ViewBag.AllDays = System.Enum.GetValues(typeof(DayOfWeek));
            return View(new CourseModel());
        }
        [HttpPost]
        public IActionResult CreateCourse(List<ScheduleInputModel> Schedules, string action)
        {
            if (action == "cancel")
            {
                return RedirectToAction("Index");
            }

            if (Schedules == null || Schedules.Count == 0)
            {
                ModelState.AddModelError("", "Please add at least one schedule.");
                return View(new CourseModel());
            }

            // Validate and process each schedule
            var coursesToAdd = new List<CourseModel>();
            foreach (var sched in Schedules)
            {
                if (string.IsNullOrWhiteSpace(sched.CourseName) ||
                    sched.NoOfDays < 1 || sched.NoOfDays > 7 ||
                    string.IsNullOrWhiteSpace(sched.Description) ||
                    sched.Date == default || string.IsNullOrWhiteSpace(sched.TimeSlot))
                {
                    ModelState.AddModelError("", "All fields are required for each schedule.");
                    return View(new CourseModel());
                }

                // Parse TimeSlot (format: "HH:mm")
                if (!TimeSpan.TryParse(sched.TimeSlot, out var parsedTime))
                {
                    ModelState.AddModelError("", "Invalid time format.");
                    return View(new CourseModel());
                }

                // Create Course and Schedule
                var course = new CourseModel
                {
                    CourseName = sched.CourseName,
                    NoOfDays = sched.NoOfDays,
                    Description = sched.Description,
                    CourseSchedules = new List<CourseScheduleModel>
            {
                new CourseScheduleModel
                {
                    FromDate = sched.Date,
                    ToDate = sched.Date.AddDays(sched.NoOfDays - 1),
                    FromTime = parsedTime,
                    ToTime = parsedTime.Add(TimeSpan.FromHours(1)) // Example: 1 hour slot
                }
            }
                };
                coursesToAdd.Add(course);
            }

            if (!ModelState.IsValid)
            {
                return View(new CourseModel());
            }

            // Save all courses and their schedules
            _context.Courses.AddRange(coursesToAdd);
            _context.SaveChanges();

            TempData["Success"] = "Courses and schedules added successfully.";
            return RedirectToAction("Index");
        }

        // Helper input model for binding
        public class ScheduleInputModel
        {
            public string CourseName { get; set; }
            public int NoOfDays { get; set; }
            public string Description { get; set; }
            public DateTime Date { get; set; }
            public string TimeSlot { get; set; }
        }
        // GET: Edit Course
        public IActionResult EditCourse(int id)
        {
            var course = _context.Courses
                .Include(c => c.CourseSchedules)
                .FirstOrDefault(c => c.CourseId == id);
            if (course == null)
                return NotFound();
            return View(course);
        }

        // POST: Edit Course
        [HttpPost]
        public IActionResult EditCourse(CourseModel model)
        {
            ModelState.Remove(nameof(model.CourseSchedules));
            ModelState.Remove(nameof(model.StudentCourses));
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Date difference validation using the first schedule
                var firstSchedule = model.CourseSchedules?.FirstOrDefault();
                if (firstSchedule != null && model.NoOfDays > 0)
                {
                    if (firstSchedule.FromDate != default && firstSchedule.ToDate != default)
                    {
                        int daysDiff = (int)(firstSchedule.ToDate.Date - firstSchedule.FromDate.Date).TotalDays + 1;
                        if (daysDiff != model.NoOfDays)
                        {
                            ModelState.AddModelError(nameof(model.NoOfDays), "The number of days must match the difference between From Date and To Date.");
                            return View(model);
                        }
                    }
                }

                var existingCourse = _context.Courses
                    .Include(c => c.CourseSchedules)
                    .FirstOrDefault(c => c.CourseId == model.CourseId);

                if (existingCourse == null)
                {
                    TempData["Error"] = "Course not found.";
                    return RedirectToAction("Index");
                }

                // Update properties
                existingCourse.CourseName = model.CourseName;
                existingCourse.Description = model.Description;
                existingCourse.NoOfDays = model.NoOfDays;
                // Schedules update logic can be added here if needed

                _context.SaveChanges();
                TempData["Success"] = "Course updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DbUpdateException dbEx)
            {
                TempData["Error"] = $"Database error: {dbEx.Message}";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An unexpected error occurred: {ex.Message}";
                return View(model);
            }
        }

        // POST: Delete Course
        [HttpPost]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses
                .Include(c => c.CourseSchedules)
                .Include(c => c.StudentCourses)
                .FirstOrDefault(c => c.CourseId == id);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction("Index");
            }

            // Remove related schedules and student courses first (if needed)
            _context.CourseSchedules.RemoveRange(course.CourseSchedules);
            _context.StudentCourses.RemoveRange(course.StudentCourses);
            _context.Courses.Remove(course);
            _context.SaveChanges();

            TempData["Success"] = "Course deleted successfully.";
            return RedirectToAction("Index");
        }

        // GET: View student enrollments for a course
        public IActionResult Enrollments(int courseId)
        {
            var course = _context.Courses
                .Include(c => c.StudentCourses)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefault(c => c.CourseId == courseId);

            if (course == null)
                return NotFound("Course not found.");

            ViewBag.CourseName = course.CourseName;
            return View(course.StudentCourses);
        }

        // GET: Details of a single course (optional)
        public IActionResult Details(int courseId)
        {
            var course = _context.Courses
                .Include(c => c.CourseSchedules)
                .Include(c => c.StudentCourses)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefault(c => c.CourseId == courseId);

            if (course == null)
                return NotFound("Course details not found.");

            return View(course);
        }

        [HttpGet]
        public IActionResult SearchCourses(string term)
        {
            var courses = _context.Courses
                .Include(c => c.CourseSchedules)
                .Where(c => string.IsNullOrEmpty(term) || c.CourseName.Contains(term))
                .ToList();

            return PartialView("_CourseRows", courses); // Returns rows only
        }
    }
}