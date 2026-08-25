using System.Security.Claims;
using JobApi.Data;
using JobApi.Dtos;
using JobApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

public class JobController : Controller
{
    private readonly AppDbContext _context;

    public JobController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _context.Jobs.ToListAsync();
        return View(jobs);
    }

    public async Task<IActionResult> Details(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        return View(job);
    }

    [Authorize(Roles = "Employer")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateJobDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var employerId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var job = new Job
        {
            Title = dto.Title,
            Description = dto.Description,
            CompanyName = dto.CompanyName,
            Location = dto.Location,
            Salary = dto.Salary,
            EmploymentType = dto.EmploymentType,
            ApplicationDeadline = dto.ApplicationDeadline,
            Category = dto.Category,
            IsPublished = true,

            EmployerId = employerId
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Employer")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        var dto = new UpdateJobDto
        {
            Title = job.Title,
            Description = job.Description,
            CompanyName = job.CompanyName,
            Location = job.Location,
            Salary = job.Salary,
            EmploymentType = job.EmploymentType,
            ApplicationDeadline = job.ApplicationDeadline,
            Category = job.Category
        };

        return View(dto);
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateJobDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        job.Title = dto.Title;
        job.Description = dto.Description;
        job.CompanyName = dto.CompanyName;
        job.Location = dto.Location;
        job.Salary = dto.Salary;
        job.EmploymentType = dto.EmploymentType;
        job.ApplicationDeadline = dto.ApplicationDeadline;
        job.Category = dto.Category;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Employer")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}