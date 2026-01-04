using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize(Roles = "InstitutionAdmin")]
    public class DepartmentsController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public DepartmentsController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var departments = await _context.Departments
                .Where(d => d.InstitutionId == user.InstitutionId)
                .ToListAsync();

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            var user = await _userManager.GetUserAsync(User);

            model.InstitutionId = user.InstitutionId.Value;
            model.CreatedAt = DateTime.UtcNow;
            model.IsActive = true;

            _context.Departments.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Department created successfully!";
            return RedirectToAction("Index");
        }
    }
}
