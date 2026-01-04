using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public DashboardController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("InstitutionAdmin"))
                return RedirectToAction("Admin");
            else if (roles.Contains("Alumni"))
                return RedirectToAction("Alumni");
            else if (roles.Contains("Student"))
                return RedirectToAction("Student");
            else
                return View();
        }

        [Authorize(Roles = "InstitutionAdmin")]
        public async Task<IActionResult> Admin()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || user.InstitutionId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Use async methods for better performance
            ViewBag.TotalAlumni = await _context.Alumni
                .CountAsync(a => a.InstitutionId == user.InstitutionId);

            ViewBag.TotalStudents = await _context.Students
                .CountAsync(s => s.InstitutionId == user.InstitutionId);

            ViewBag.TotalEvents = await _context.Events
                .CountAsync(e => e.InstitutionId == user.InstitutionId);

            ViewBag.TotalJobs = await _context.JobPostings
                .CountAsync(j => j.InstitutionId == user.InstitutionId);

            // CRITICAL FIX: Include() must come BEFORE ToList()
            ViewBag.RecentAlumni = await _context.Alumni
                .Where(a => a.InstitutionId == user.InstitutionId)
                .Include(a => a.Department)  // Include BEFORE materialization
                .Include(a => a.Batch)       // Include BEFORE materialization
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();  // Use async version

            return View();
        }

        [Authorize(Roles = "Alumni")]
        public async Task<IActionResult> Alumni()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var alumni = await _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Include(a => a.AcademicPrograms)
                .Include(a => a.AlumniWorkExperiences)
                .FirstOrDefaultAsync(a => a.UserId == user.Id);

            if (alumni == null)
            {
                TempData["Error"] = "Alumni profile not found. Please complete your profile.";
                return RedirectToAction("Create", "Alumni");
            }

            // Use async methods
            ViewBag.RegisteredEvents = await _context.EventRegistrations
                .Where(er => er.UserId == user.Id)
                .Include(er => er.Event)
                .OrderByDescending(er => er.RegisteredAt)
                .Take(5)
                .ToListAsync();

            ViewBag.JobApplications = await _context.JobApplications
                .Where(ja => ja.ApplicantUserId == user.Id)
                .Include(ja => ja.Job)
                .OrderByDescending(ja => ja.AppliedAt)
                .Take(5)
                .ToListAsync();

            return View(alumni);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Student()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Batch)
                .Include(s => s.AcademicPrograms)
                .FirstOrDefaultAsync(s => s.UserId == user.Id);

            if (student == null)
            {
                TempData["Error"] = "Student profile not found. Please complete your profile.";
                return RedirectToAction("Create", "Students");
            }

            ViewBag.UpcomingEvents = await _context.Events
                .Where(e => e.InstitutionId == user.InstitutionId
                         && e.StartDateTime > DateTime.Now
                         && e.IsPublished == true)
                .OrderBy(e => e.StartDateTime)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentJobs = await _context.JobPostings
                .Where(j => j.InstitutionId == user.InstitutionId
                         && j.IsActive == true
                         && (j.ExpiresAt == null || j.ExpiresAt > DateTime.Now))
                .OrderByDescending(j => j.PostedAt)
                .Take(10)
                .ToListAsync();

            return View(student);
        }
    }
}