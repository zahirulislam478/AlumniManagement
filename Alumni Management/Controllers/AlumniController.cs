using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize]
    public class AlumniController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public AlumniController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string searchName, int? departmentId, int? batchId, int? graduationYear)
        {
            var user = await _userManager.GetUserAsync(User);
            var query = _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Where(a => a.InstitutionId == user.InstitutionId && a.IsActive);

            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(a => a.FirstName.Contains(searchName) || a.LastName.Contains(searchName));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(a => a.DepartmentId == departmentId.Value);
            }

            if (batchId.HasValue)
            {
                query = query.Where(a => a.BatchId == batchId.Value);
            }

            if (graduationYear.HasValue)
            {
                query = query.Where(a => a.GraduationYear == graduationYear.Value);
            }

            ViewBag.Departments = _context.Departments.Where(d => d.InstitutionId == user.InstitutionId).ToList();
            ViewBag.Batches = _context.Batches.Where(b => b.InstitutionId == user.InstitutionId).ToList();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var alumni = await _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Include(a => a.AcademicPrograms)
                .Include(a => a.AlumniWorkExperiences)
                .Include(a => a.AlumniEducations)
                .Include(a => a.AlumniAchievements)
                .FirstOrDefaultAsync(a => a.AlumniId == id);

            if (alumni == null)
                return NotFound();

            return View(alumni);
        }

        [Authorize(Roles = "Alumni")]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            var alumni = await _context.Alumni
                .Include(a => a.AlumniWorkExperiences)
                .Include(a => a.AlumniEducations)
                .FirstOrDefaultAsync(a => a.UserId == user.Id);

            if (alumni == null)
                return NotFound();

            return View(alumni);
        }

        [Authorize(Roles = "Alumni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Alumnus model)
        {
            var user = await _userManager.GetUserAsync(User);
            var alumni = await _context.Alumni.FirstOrDefaultAsync(a => a.UserId == user.Id);

            if (alumni == null)
                return NotFound();

            alumni.FirstName = model.FirstName;
            alumni.LastName = model.LastName;
            alumni.Phone = model.Phone;
            alumni.CurrentCompany = model.CurrentCompany;
            alumni.CurrentDesignation = model.CurrentDesignation;
            alumni.CurrentIndustry = model.CurrentIndustry;
            alumni.LinkedIn = model.LinkedIn;
            alumni.Bio = model.Bio;
            alumni.ShowEmail = model.ShowEmail;
            alumni.ShowPhone = model.ShowPhone;
            alumni.IsAvailableForMentorship = model.IsAvailableForMentorship;
            alumni.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Details", new { id = alumni.AlumniId });
        }
    }
}
