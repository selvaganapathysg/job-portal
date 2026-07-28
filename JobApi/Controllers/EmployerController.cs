using JobApi.Data;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployerController: ControllerBase
{
    private readonly AppDbContext _context;

    public EmployerController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployers()
    {
        var employers = await _context.Employers.ToListAsync();

        return Ok(employers);
    }

    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployerById(Guid id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound("Employer not found");
        }

        return Ok(employer);
    }

    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployer(Guid id, UpdateEmployerDto dto)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound("Employer not found");
        }

        employer.CompanyName = dto.CompanyName;
        employer.Email = dto.Email;
        employer.Website = dto.Website;
        employer.PhoneNumber = dto.PhoneNumber;

        await _context.SaveChangesAsync();

        return Ok(employer);
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployer(Guid id)
    {
        var employer = await _context.Employers.FindAsync(id);

        if (employer == null)
        {
            return NotFound("Employer not found");
        }

        _context.Employers.Remove(employer);

        await _context.SaveChangesAsync();

        return Ok("Employer deleted successfully");
    }
}