using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize(Roles = "InstitutionAdmin")]
    public class StudentsController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public StudentsController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var students = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Batch)
                .Include(s => s.User)
                .Where(s => s.InstitutionId == user.InstitutionId)
                .ToListAsync();

            return View(students);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Batch)
                .Include(s => s.AcademicPrograms)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConvertToAlumni(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            var alumni = new Alumnus
            {
                InstitutionId = student.InstitutionId,
                UserId = student.UserId,
                StudentId = student.StudentId,
                AlumniIdNumber = $"ALU{DateTime.Now.Year}{student.StudentId}",
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Phone = student.Phone,
                DepartmentId = student.DepartmentId,
                ProgramId = student.ProgramId,
                BatchId = student.BatchId,
                AdmissionYear = student.AdmissionYear,
                GraduationYear = DateTime.Now.Year,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Alumni.Add(alumni);

            student.IsConverted = true;

            var userRoles = await _userManager.GetRolesAsync(student.User);
            await _userManager.RemoveFromRolesAsync(student.User, userRoles);
            await _userManager.AddToRoleAsync(student.User, "Alumni");

            await _context.SaveChangesAsync();

            TempData["Success"] = "Student converted to alumni successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            student.RegistrationStatus = "Verified";
            student.User.IsActive = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Student approved successfully!";
            return RedirectToAction("Index");
        }
    }
}
