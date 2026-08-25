using JobApi.Data;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

public class EmployerController : Controller
{
    private readonly AppDbContext _context;

    public EmployerController(AppDbContext context)
    {
        _context = context;
    }

    // Show all employers
    public async Task<IActionResult> Index()
    {
        var employers = await _context.Employers.ToListAsync();
        return View(employers);
    }

    // Show employer details
    public async Task<IActionResult> Details(Guid id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound();
        }

        return View(employer);
    }

    // Show edit page
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound();
        }

        var dto = new UpdateEmployerDto
        {
            CompanyName = employer.CompanyName,
            Email = employer.Email,
            Website = employer.Website,
            PhoneNumber = employer.PhoneNumber
        };

        return View(dto);
    }

    // Save employer
    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, UpdateEmployerDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound();
        }

        employer.CompanyName = dto.CompanyName;
        employer.Email = dto.Email;
        employer.Website = dto.Website;
        employer.PhoneNumber = dto.PhoneNumber;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Delete employer
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound();
        }

        _context.Employers.Remove(employer);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}