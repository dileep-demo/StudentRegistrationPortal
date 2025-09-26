using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMVC.ViewModels;
using StudentPortal.Data;
using StudentPortal.ViewModels;

namespace StudentPortal.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentStudentId =>
            HttpContext.Session.GetInt32("StudentId")
            ?? int.Parse(User.FindFirst("StudentId").Value);

        //===========================
        // AUTHENTICATION ACTIONS
        //===========================
        [AllowAnonymous]
        public IActionResult SignUp()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp([Bind(Prefix = "Register")] RegisterStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var vm = new AuthViewModels { Register = model, Login = new LoginViewModel() };
                return View("Login", vm);
            }

            if (_context.Students.Any(s => s.Email == model.Email))
            {
                ModelState.AddModelError(string.Empty, "Email is already registered.");
                var vm = new AuthViewModels { Register = model, Login = new LoginViewModel() };
                return View("Login", vm);
            }

            if (!model.TermsAccepted)
            {
                ModelState.AddModelError("TermsAccepted", "You must accept the Terms of Use.");
                var vm = new AuthViewModels { Register = model, Login = new LoginViewModel() };
                return View("Login", vm);
            }

            if (model.Password.Length < 8)
            {
                ModelState.AddModelError("Password", "Password must be at least 8 characters long.");
                var vm = new AuthViewModels { Register = model, Login = new LoginViewModel() };
                return View("Login", vm);
            }

            var student = new StudentModel
            {
                UserName = model.Name,
                Email = model.Email,
                Password = model.Password,
                UserRole = "student"
            };
            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            var vm = new AuthViewModels
            {
                Register = new RegisterStudentViewModel(),
                Login = new LoginViewModel()
            };
            return View(vm);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([Bind(Prefix = "Login")] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var vm = new AuthViewModels { Register = new RegisterStudentViewModel(), Login = model };
                return View(vm);
            }

            var student = _context.Students
                .FirstOrDefault(s => s.Email == model.Email && s.Password == model.Password);

            if (student == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                var vm = new AuthViewModels { Register = new RegisterStudentViewModel(), Login = model };
                return View(vm);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, student.Email),
                new Claim(ClaimTypes.Role, student.UserRole.ToLower()),
                new Claim("StudentId", student.StudentId.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal);

            HttpContext.Session.SetInt32("StudentId", student.StudentId);

            if (student.UserRole.Equals("admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("CourseList", new { id = student.StudentId });
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        //===========================
        // COURSE LISTING & PAGINATION
        //===========================
        [Authorize]
        public IActionResult CourseList(
            string searchTerm = "",
            int page = 1,
            int pageSize = 10,
            string tab = "course",
            int? updatedCourseId = null)
        {
            ViewBag.Tab = tab;

            if (updatedCourseId.HasValue)
                RevalidateUpdatedCourse(updatedCourseId.Value);

            var selectedCourseIds = _context.StudentCourses
                .Where(sc => sc.StudentId == CurrentStudentId)
                .Select(sc => sc.CourseId)
                .ToList();
            ViewBag.SelectedCourseIds = selectedCourseIds;

            if (tab == "selected")
            {
                var selected = _context.StudentCourses
                    .Where(sc => sc.StudentId == CurrentStudentId)
                    .Include(sc => sc.Course)
                        .ThenInclude(c => c.CourseSchedules)
                    .Select(sc => sc.Course)
                    .ToList();

                return View("SelectCourseList", selected);
            }

            try
            {
                var query = _context.Courses
                    .Include(c => c.CourseSchedules)
                    .Include(c => c.StudentCourses)
                        .ThenInclude(sc => sc.Student)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(c =>
                        c.CourseName.ToLower().Contains(searchTerm) ||
                        c.Description.ToLower().Contains(searchTerm));
                }

                var total = query.Count();
                var paged = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
                ViewBag.CurrentPage = page;
                ViewBag.SearchTerm = searchTerm;

                return View(paged);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An unexpected error occurred: {ex.Message}";
                return View(new List<CourseModel>());
            }
        }

        [Authorize]
        [HttpGet]
        public IActionResult Select(int id)
        {
            // This can be used for AJAX or modal selection
            return Ok();
        }

        // Handles form POST from the “Select Date & Time” modal
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectCourse(int courseId, DateTime fromDate, DateTime toDate, TimeSpan fromTime, TimeSpan toTime)
        {
            // 1) Conflict detection against THIS student’s existing schedules
            var mySchedules = _context.StudentCourses
                .Where(sc => sc.StudentId == CurrentStudentId)
                .Include(sc => sc.Course)
                    .ThenInclude(c => c.CourseSchedules)
                .SelectMany(sc => sc.Course.CourseSchedules)
                .ToList();

            if (mySchedules.Any(x =>
                    x.FromDate == fromDate &&
                    x.ToDate == toDate &&
                    x.FromTime == fromTime &&
                    x.ToTime == toTime))
            {
                TempData["Conflict"] =
                    $"You already have a course at {fromDate:d} {fromTime:hh\\:mm} - {toDate:d} {toTime:hh\\:mm}.";
                return RedirectToAction("CourseList", new { tab = "course" });
            }

            // 2) Enroll the student
            var enrollment = new StudentCourseModel
            {
                StudentId = CurrentStudentId,
                CourseId = courseId
            };
            _context.StudentCourses.Add(enrollment);
            _context.SaveChanges();

            // 3) Persist the one schedule they picked
            var sched = new CourseScheduleModel
            {
                CourseId = courseId,
                FromDate = fromDate,
                ToDate = toDate,
                FromTime = fromTime,
                ToTime = toTime
            };
            _context.CourseSchedules.Add(sched);
            _context.SaveChanges();

            TempData["Success"] =
                $"Course selected for {fromDate:d} {fromTime:hh\\:mm} - {toDate:d} {toTime:hh\\:mm}.";
            return RedirectToAction("CourseList", new { tab = "course" });
        }

        //===========================
        // UNREGISTER (DELETE) ACTION
        //===========================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var enrollment = _context.StudentCourses
                .FirstOrDefault(sc =>
                    sc.CourseId == id &&
                    sc.StudentId == CurrentStudentId);

            if (enrollment == null)
            {
                TempData["Error"] = "Enrollment not found.";
                return RedirectToAction("CourseList", new { tab = "selected" });
            }

            _context.StudentCourses.Remove(enrollment);
            _context.SaveChanges();

            TempData["Success"] =
                "You have been unregistered from the course.";
            return RedirectToAction("CourseList", new { tab = "selected" });
        }

        //===========================
        // FORGOT PASSWORD
        //===========================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModels model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var student = await _context.Students
                .SingleOrDefaultAsync(s => s.Email == model.Email);
            if (student == null)
            {
                ModelState.AddModelError(string.Empty, "No account found with that email.");
                return View(model);
            }

            student.Password = model.Password;
            await _context.SaveChangesAsync();
            return RedirectToAction("Login");
        }

        //===========================
        // PARTIAL DETAILS VIEW
        //===========================
        [Authorize]
        [HttpGet]
        public IActionResult DetailsPartial(int id)
        {
            var courseEntity = _context.Courses
                .Include(c => c.CourseSchedules)
                .FirstOrDefault(c => c.CourseId == id);

            if (courseEntity == null) return NotFound();

            var vm = new CourseModel
            {
                CourseId = courseEntity.CourseId,
                CourseName = courseEntity.CourseName,
                Description = courseEntity.Description,
                NoOfDays = courseEntity.NoOfDays,
                CourseSchedules = courseEntity.CourseSchedules.ToList()
            };

            return PartialView("DetailsPartial", vm);
        }

        //===========================
        // CONFLICT REVALIDATION
        //===========================
        private void RevalidateUpdatedCourse(int updatedCourseId)
        {
            var updatedSchedules = _context.Courses
                .Include(c => c.CourseSchedules)
                .FirstOrDefault(c => c.CourseId == updatedCourseId)?
                .CourseSchedules;

            if (updatedSchedules == null) return;

            var enrollment = _context.StudentCourses
                .FirstOrDefault(sc =>
                    sc.CourseId == updatedCourseId &&
                    sc.StudentId == CurrentStudentId);
            if (enrollment == null) return;

            var otherSchedules = _context.StudentCourses
                .Where(sc =>
                    sc.StudentId == CurrentStudentId &&
                    sc.CourseId != updatedCourseId)
                .Include(sc => sc.Course)
                    .ThenInclude(c => c.CourseSchedules)
                .SelectMany(sc => sc.Course.CourseSchedules)
                .ToList();

            foreach (var x in otherSchedules)
            {
                if (updatedSchedules.Any(y =>
                        y.FromDate == x.FromDate &&
                        y.ToDate == x.ToDate &&
                        y.FromTime == x.FromTime &&
                        y.ToTime == x.ToTime))
                {
                    _context.StudentCourses.Remove(enrollment);
                    _context.SaveChanges();
                    TempData["Conflict"] =
                        $"After admin change, your enrollment was dropped due to a schedule conflict.";
                    return;
                }
            }
        }

        [Authorize]
        [HttpPost]
        public JsonResult ValidateSchedule(int courseId, DateTime fromDate, DateTime toDate, TimeSpan fromTime, TimeSpan toTime)
        {
            // 1) Does this course even offer that date & time?
            var offered = _context.Courses
                .Where(c => c.CourseId == courseId)
                .SelectMany(c => c.CourseSchedules)
                .Any(s => s.FromDate == fromDate
                       && s.ToDate == toDate
                       && s.FromTime == fromTime
                       && s.ToTime == toTime);

            if (!offered)
            {
                return Json(new
                {
                    success = false,
                    message = "That date/time is not available for this course."
                });
            }

            // 2) Does the student already have another course at that slot?
            var conflict = _context.StudentCourses
                .Where(sc => sc.StudentId == CurrentStudentId)
                .Include(sc => sc.Course)
                    .ThenInclude(c => c.CourseSchedules)
                .SelectMany(sc => sc.Course.CourseSchedules)
                .FirstOrDefault(s => s.FromDate == fromDate
                                  && s.ToDate == toDate
                                  && s.FromTime == fromTime
                                  && s.ToTime == toTime);

            if (conflict != null)
            {
                var conflictCourseName = _context.CourseSchedules
                    .Where(cs => cs.FromDate == conflict.FromDate
                              && cs.ToDate == conflict.ToDate
                              && cs.FromTime == conflict.FromTime
                              && cs.ToTime == conflict.ToTime)
                    .Include(cs => cs.Course)
                    .Select(cs => cs.Course.CourseName)
                    .FirstOrDefault();

                return Json(new
                {
                    success = false,
                    message = $"Time conflict detected with '{conflictCourseName}'."
                });
            }

            // All good
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult CheckAlreadySelected(int courseId)
        {
            var studentId = CurrentStudentId;
            bool already = _context.StudentCourses
                             .Any(sc => sc.StudentId == studentId && sc.CourseId == courseId);
            return Json(new { alreadySelected = already });
        }
    }
}