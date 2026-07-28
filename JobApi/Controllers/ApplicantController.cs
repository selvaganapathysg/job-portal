using JobApi.Data;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ApplicantController: ControllerBase
{
    private readonly AppDbContext _context;
    public ApplicantController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetApplicant()
    {
        var applicants = await _context.Applicants.ToListAsync();

        return Ok(applicants);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetApplicantById(Guid id)
    {
        var applicant = await _context.Applicants.FindAsync(id);

        if(applicant == null)
        {
            return NotFound("applicant is null");
        }

        return Ok(applicant);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApplicant(Guid id, UpdateApplicantDto dto)
    {
        var applicant = await _context.Applicants.FindAsync(id);

        if(applicant == null)
        {
            return NotFound("applicant not found");
        }

        applicant.FullName = dto.FullName;
        applicant.Email = dto.Email;
        applicant.PhoneNumber = dto.PhoneNumber;
        applicant.ResumeUrl = dto.ResumeUrl;

        await _context.SaveChangesAsync();

        return Ok(applicant);
    }
}