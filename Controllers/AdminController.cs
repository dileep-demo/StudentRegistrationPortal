using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;
using System.Collections.Generic;
using System.Linq;

namespace StudentPortal.Controllers
{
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

        // POST: Create Course + Multiple Schedules
        [HttpPost]
        public IActionResult CreateCourse(CourseModel course, string action)
        {
            if (action == "cancel")
            {
                return RedirectToAction("Index");
            }

            ModelState.Remove(nameof(course.CourseSchedules));
            ModelState.Remove(nameof(course.StudentCourses));

            // Duplicate name check (case-insensitive, trims whitespace)
            bool courseExists = _context.Courses
                .Any(c => c.CourseName.Trim().ToLower() == course.CourseName.Trim().ToLower());

            if (courseExists)
            {
                ModelState.AddModelError(nameof(course.CourseName), "The given course already exists.");
            }

            // Date difference validation
            if (course.FromDate.HasValue && course.ToDate.HasValue && course.NoOfDays > 0)
            {
                // Calculate the difference in days (inclusive)
                int daysDiff = (int)(course.ToDate.Value.Date - course.FromDate.Value.Date).TotalDays + 1;
                if (daysDiff != course.NoOfDays)
                {
                    ModelState.AddModelError(nameof(course.NoOfDays), "The number of days must match the difference between From Date and To Date.");
                }
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fix the errors in your course form.";
                return View(course);
            }

            if (action == "add")
            {
                _context.Courses.Add(course);
                _context.SaveChanges();

                TempData["Success"] = "Course basic details added. Please add schedule and click Save.";
                return View(course);
            }

            if (action == "save")
            {
                _context.Courses.Add(course);
                _context.SaveChanges();

                if (course.FromDate.HasValue && course.FromTime.HasValue)
                {
                    var schedule = new CourseScheduleModel
                    {
                        ScheduleDate = course.FromDate.Value,
                        Time = course.FromTime.Value,
                        CourseId = course.CourseId
                    };
                    _context.CourseSchedules.Add(schedule);
                    _context.SaveChanges();
                }

                TempData["Success"] = "Course and schedule added successfully.";
                return RedirectToAction("Index");
            }

            return View(course);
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
                    TempData["Error"] = "Please fix the errors in your course form.";
                    return View(model);
                }

                if (model.FromDate.HasValue && model.ToDate.HasValue && model.NoOfDays > 0)
                {
                    // Calculate the difference in days (inclusive)
                    int daysDiff = (int)(model.ToDate.Value.Date - model.FromDate.Value.Date).TotalDays + 1;
                    if (daysDiff != model.NoOfDays)
                    {
                        ModelState.AddModelError(nameof(model.NoOfDays), "The number of days must match the difference between From Date and To Date.");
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
                existingCourse.FromDate = model.FromDate;
                existingCourse.FromTime = model.FromTime;
                existingCourse.ToDate = model.ToDate;
                existingCourse.ScheduledTime = model.ScheduledTime;
                // If you want to update schedules, add logic here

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
    }
}