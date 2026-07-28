using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JobApi.Data;
using JobApi.Dtos;
using JobApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace JobApi.Services;

public class EmployerAuthService(AppDbContext context, IConfiguration configuration): IEmployerAuthService
{
    public async Task<Employer?> RegisterAsync(RegisterEmployerDto request)
    {
        if(await context.Employers.AnyAsync(e => e.Email == request.Email))
        {
            return null;
        }
        
        var employer = new Employer();

        var hashedpassword = new PasswordHasher<Employer>().HashPassword(employer,request.Password);

        employer.Email = request.Email;
        employer.PasswordHash = hashedpassword;
        employer.CompanyName = request.CompanyName;
        employer.PhoneNumber = request.PhoneNumber;
        employer.Website = request.Website;

        context.Employers.Add(employer);
        await context.SaveChangesAsync();
        
        return employer;
    }

    public async Task<string?> LoginAsync(LoginEmployerDto request)
    {
        var employer = await context.Employers.FirstOrDefaultAsync(e => e.Email == request.Email);

        if(employer is null)
        {
            return null;
        }       

        if(new PasswordHasher<Employer>().VerifyHashedPassword(employer, employer.PasswordHash,request.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken(employer);
    }
    

    private string CreateToken(Employer employer)
    {
        var claims = new List<Claim>
        {   
            new Claim(ClaimTypes.Name, employer.CompanyName),
            new Claim(ClaimTypes.NameIdentifier, employer.Id.ToString()),
            new Claim(ClaimTypes.Role, employer.Role)
        };   

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("AppSettings:Issuer"),
            audience: configuration.GetValue<string>("AppSettings:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds
        ); 

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

    }
}