using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize(Roles = "InstitutionAdmin")]
    public class BatchesController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public BatchesController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var batches = await _context.Batches
                .Include(b => b.Department)
                .Where(b => b.InstitutionId == user.InstitutionId)
                .ToListAsync();

            return View(batches);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.Departments = await _context.Departments
                .Where(d => d.InstitutionId == user.InstitutionId)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Batch model)
        {
            var user = await _userManager.GetUserAsync(User);

            model.InstitutionId = user.InstitutionId.Value;
            model.CreatedAt = DateTime.UtcNow;
            model.IsActive = true;

            _context.Batches.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Batch created successfully!";
            return RedirectToAction("Index");
        }
    }
}
