namespace JobApi.Controllers;

using JobApi.Models;
using JobApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using JobApi.Services;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService): ControllerBase
{   
    
    [HttpPost("register")]
    public async Task<ActionResult<Applicant>> Register(RegisterApplicantDto request)
    {
        var applicant = await authService.RegisterAsync(request);
        if (applicant is null)
        {
            return BadRequest("Username already exists");
        }

        return Ok(applicant);  
    }   

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginDto request)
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

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult AdminOnlyEndPoints()
    {
        return Ok("you are admin");
    }

    
}  