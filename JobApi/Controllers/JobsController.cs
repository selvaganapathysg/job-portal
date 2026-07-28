using System.Reflection.Metadata.Ecma335;

namespace JobApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using JobApi.Models;
using JobApi.Data;
using JobApi.Dtos;

[ApiController]
[Route("api/[Controller]")]
public class Jobcontroller: ControllerBase
{   
    private readonly AppDbContext _context;

    public Jobcontroller(AppDbContext context)
    {
        _context = context; 
    }

    [HttpGet]
    public IActionResult GetJobs()
    {
        var jobs = _context.Jobs.ToList();

        return Ok(jobs);
    }    

    [HttpGet("{id}")]
    public IActionResult GetJobById(int id)
    {
        var job = _context.Jobs.Find(id);

        if (job == null)
        {
        return NotFound("Job not found");
        }

        return Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob(CreateJobDto dto)
    {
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
            IsPublished  = true
            
        };

        _context.Jobs.Add(job);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetJobById),new {id = job.Id},job);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, UpdateJobDto dto)
    {
        var job = await _context.Jobs.FindAsync(id);

        if(job == null)
        {
            return NotFound("job not found");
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

        return Ok(job);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if(job == null)
        {
            return NotFound("job not found");
        }

        _context.Jobs.Remove(job);

        await _context.SaveChangesAsync();

        return Ok("job deleted successfully");
    }
}