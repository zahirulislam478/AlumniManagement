using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly AlumniDbContext _context;
        private readonly UserManager<User> _userManager;

        public EventsController(AlumniDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string eventType)
        {
            var query = _context.Events
                .Include(e => e.Institution)
                .Where(e => e.IsPublished == true && e.StartDateTime > DateTime.Now);

            if (!string.IsNullOrEmpty(eventType))
            {
                query = query.Where(e => e.EventType == eventType);
            }

            var events = await query.OrderBy(e => e.StartDateTime).ToListAsync();
            return View(events);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var eventDetail = await _context.Events
                .Include(e => e.Institution)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (eventDetail == null)
                return NotFound();

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                ViewBag.IsRegistered = await _context.EventRegistrations
                    .AnyAsync(er => er.EventId == id && er.UserId == user.Id);
            }

            return View(eventDetail);
        }

        [Authorize(Roles = "InstitutionAdmin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "InstitutionAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model)
        {
            var user = await _userManager.GetUserAsync(User);

            model.InstitutionId = user.InstitutionId.Value;
            model.CreatedBy = user.Id;
            model.CreatedAt = DateTime.UtcNow;
            model.IsPublished = true;
            model.PublishedAt = DateTime.UtcNow;

            _context.Events.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event created successfully!";
            return RedirectToAction("Details", new { id = model.EventId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId)
        {
            var user = await _userManager.GetUserAsync(User);

            var eventDetail = await _context.Events.FindAsync(eventId);
            if (eventDetail == null)
                return NotFound();

            var existingRegistration = await _context.EventRegistrations
                .AnyAsync(er => er.EventId == eventId && er.UserId == user.Id);

            if (existingRegistration)
            {
                TempData["Error"] = "You are already registered for this event.";
                return RedirectToAction("Details", new { id = eventId });
            }

            var registration = new EventRegistration
            {
                EventId = eventId,
                UserId = user.Id,
                RegistrationStatus = "Registered",
                RegisteredAt = DateTime.UtcNow
            };

            _context.EventRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Successfully registered for the event!";
            return RedirectToAction("Details", new { id = eventId });
        }
    }
}
