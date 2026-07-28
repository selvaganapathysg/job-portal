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


public class AuthService(AppDbContext context, IConfiguration configuration): IAuthService
{
    public async Task<Applicant?> RegisterAsync(RegisterApplicantDto request)
    {
        
        if(await context.Applicants.AnyAsync(u => u.Username == request.Username))
        {
            return null;
        }

        var applicant = new Applicant();
        
        var hashedpassword = new PasswordHasher<Applicant>().HashPassword(applicant, request.Password);

        applicant.Username = request.Username;
        applicant.PasswordHash = hashedpassword;
        applicant.Email = request.Email;
        applicant.FullName = request.FullName;
        applicant.PhoneNumber = request.PhoneNumber;

        context.Applicants.Add(applicant);
        await context.SaveChangesAsync();

        return applicant;

    }

    public async Task<string?> LoginAsync(LoginDto request)
    {
        var applicant = await context.Applicants.FirstOrDefaultAsync(u => u.Username == request.username);
        if(applicant is null)
        {
            return null;
        }

        if(new PasswordHasher<Applicant>().VerifyHashedPassword(applicant, applicant.PasswordHash, request.password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken(applicant);
    }

    private string CreateToken(Applicant applicant)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, applicant.Username),
            new Claim(ClaimTypes.NameIdentifier, applicant.Id.ToString()),
            new Claim(ClaimTypes.Role, applicant.Role)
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