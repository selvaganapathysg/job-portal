using JobApi.Data;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

public class ApplicantController : Controller
{
    private readonly AppDbContext _context;

    public ApplicantController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var applicants = await _context.Applicants.ToListAsync();
        return View(applicants);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var applicant = await _context.Applicants.FindAsync(id);

        if (applicant == null)
        {
            return NotFound();
        }

        return View(applicant);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var applicant = await _context.Applicants.FindAsync(id);

        if (applicant == null)
        {
            return NotFound();
        }

        var dto = new UpdateApplicantDto
        {
            FullName = applicant.FullName,
            Email = applicant.Email,
            PhoneNumber = applicant.PhoneNumber,
            ResumeUrl = applicant.ResumeUrl
        };

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, UpdateApplicantDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var applicant = await _context.Applicants.FindAsync(id);

        if (applicant == null)
        {
            return NotFound();
        }

        applicant.FullName = dto.FullName;
        applicant.Email = dto.Email;
        applicant.PhoneNumber = dto.PhoneNumber;
        applicant.ResumeUrl = dto.ResumeUrl;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}