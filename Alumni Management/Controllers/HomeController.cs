using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AlumniManagement.Web.Models;
using AlumniManagement.Infrastructure.Data;

namespace Alumni_Management.Controllers;

public class HomeController : Controller
{
    private readonly AlumniDbContext _context;

    public HomeController(AlumniDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var stats = new
        {
            TotalAlumni = _context.Alumni.Count(),
            TotalStudents = _context.Students.Count(),
            TotalEvents = _context.Events.Count(),
            TotalJobs = _context.JobPostings.Where(j => j.IsActive == true).Count()
        };

        ViewBag.Stats = stats;
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
