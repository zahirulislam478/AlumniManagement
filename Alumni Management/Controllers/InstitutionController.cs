using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize(Roles = "SuperAdmin,InstitutionAdmin")]
    public class InstitutionController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly ILogger<InstitutionController> _logger;

        public InstitutionController(AlumniDbContext context, ILogger<InstitutionController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("InstitutionName,InstitutionCode,InstitutionType,Email,Phone,Address,City,District,Division,Country")] Institution institution)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    institution.IsActive = true;
                    institution.CreatedAt = DateTime.UtcNow;

                    _context.Add(institution);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Institution created successfully!";
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating institution");
                ModelState.AddModelError(string.Empty, "An error occurred while creating the institution.");
            }

            return View(institution);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var institutions = await _context.Institutions
                .Where(i => i.IsActive)
                .OrderBy(i => i.InstitutionName)
                .ToListAsync();

            return Json(new { success = true, data = institutions });
        }
    }
}
