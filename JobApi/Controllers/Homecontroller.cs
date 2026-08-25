using JobApi.Data;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _context.Jobs
            .Where(j => j.IsPublished && j.ApplicationDeadline >= DateTime.Now)
            .ToListAsync();

        return View(jobs);
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Contact(ContactDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        TempData["Success"] = "Message sent successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string search)
    {
        var jobs = await _context.Jobs
            .Where(j =>j.IsPublished && j.ApplicationDeadline >= DateTime.Now && (
                j.Title.Contains(search) ||
                j.CompanyName.Contains(search) ||
                j.Location.Contains(search) ||
                j.Category.Contains(search)))
            .ToListAsync();

        return View("Index", jobs);
    }
}