using System.Security.Claims;
using JobApi.Data;
using JobApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

[Authorize]
public class ApplicationController : Controller
{
    private readonly AppDbContext _context;

    public ApplicationController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Applicant")]
    [HttpPost]
    public async Task<IActionResult> Apply(int jobId)
    {
        var applicantId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var job = await _context.Jobs.FindAsync(jobId);

        if (job == null)
        {
            return NotFound("Job not found.");
        }

        bool alreadyApplied = await _context.Applications.AnyAsync(a =>
            a.JobId == jobId &&
            a.ApplicantId == applicantId);

        if (alreadyApplied)
        {
            return View("AlreadyApplied");
        }

        var application = new Application
        {
            ApplicantId = applicantId,
            JobId = jobId,
            AppliedOn = DateTime.UtcNow,
            Status = "Pending"
        };

        _context.Applications.Add(application);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Job");
    }

    [Authorize(Roles = "Applicant")]
    public async Task<IActionResult> MyApplications()
    {
        var applicantId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var applications = await _context.Applications
            .Include(a => a.Job)
            .Where(a => a.ApplicantId == applicantId)
            .ToListAsync();

        return View(applications);
    }

    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> Applicants(int jobId)
    {
        var applications = await _context.Applications
            .Include(a => a.Applicant)
            .Include(a => a.Job)
            .Where(a => a.JobId == jobId)
            .ToListAsync();

        return View(applications);
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var application = await _context.Applications.FindAsync(id);

        if (application == null)
        {
            return NotFound();
        }

        application.Status = status;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Applicants),
            new { jobId = application.JobId });
    }
}