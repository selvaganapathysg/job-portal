using JobApi.Dtos;
using JobApi.Models;
using JobApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class EmployerAuthController(IEmployerAuthService authService): ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<Employer>> Register(RegisterEmployerDto dto)
    {
        var employer = await authService.RegisterAsync(dto);
        if (employer is null)
        {
            return BadRequest("Company already exists");
        }

        return Ok(employer); 
    } 

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginEmployerDto request)
    {
        var token = await authService.LoginAsync(request);
        if(token is null)
        {
            return BadRequest("Invalid username or password"); 
        }

        return Ok(token);
        
    }

    [Authorize]
    [HttpGet]
    public IActionResult AuthenticatedOnlyEndPoint()
    {
        return Ok("you are authenticated!");
    }
}