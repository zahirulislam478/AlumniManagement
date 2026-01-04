using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize]
    public class JobsController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public JobsController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string keywords, string location, string jobType)
        {
            var user = await _userManager.GetUserAsync(User);
            var query = _context.JobPostings
                .Include(j => j.Institution)
                .Where(j => j.InstitutionId == user.InstitutionId && j.IsActive == true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(j => j.JobTitle.Contains(keywords) || j.JobDescription.Contains(keywords));
            }

            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(j => j.Location.Contains(location));
            }

            if (!string.IsNullOrEmpty(jobType))
            {
                query = query.Where(j => j.JobType == jobType);
            }

            var jobs = await query.OrderByDescending(j => j.PostedAt).ToListAsync();
            return View(jobs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.JobPostings
                .Include(j => j.Institution)
                .Include(j => j.PostedByAlumni)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
                return NotFound();

            job.ViewCount++;
            await _context.SaveChangesAsync();

            var user = await _userManager.GetUserAsync(User);
            ViewBag.HasApplied = await _context.JobApplications
                .AnyAsync(ja => ja.JobId == id && ja.ApplicantUserId == user.Id);

            return View(job);
        }

        [Authorize(Roles = "Alumni")]
        [HttpGet]
        public IActionResult Post()
        {
            return View();
        }

        [Authorize(Roles = "Alumni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(JobPosting model)
        {
            var user = await _userManager.GetUserAsync(User);
            var alumni = await _context.Alumni.FirstOrDefaultAsync(a => a.UserId == user.Id);

            model.InstitutionId = user.InstitutionId.Value;
            model.PostedByUserId = user.Id;
            model.PostedByAlumniId = alumni?.AlumniId;
            model.PostedAt = DateTime.UtcNow;
            model.IsActive = true;

            _context.JobPostings.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Job posted successfully!";
            return RedirectToAction("Details", new { id = model.JobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, string coverLetter)
        {
            var user = await _userManager.GetUserAsync(User);

            var application = new JobApplication
            {
                JobId = jobId,
                ApplicantUserId = user.Id,
                CoverLetter = coverLetter,
                ApplicationStatus = "Submitted",
                AppliedAt = DateTime.UtcNow
            };

            _context.JobApplications.Add(application);

            var job = await _context.JobPostings.FindAsync(jobId);
            if (job != null)
            {
                job.ApplicationCount++;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Application submitted successfully!";
            return RedirectToAction("Details", new { id = jobId });
        }
    }
}
