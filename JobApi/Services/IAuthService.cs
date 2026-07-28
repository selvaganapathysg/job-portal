using JobApi.Dtos;
using JobApi.Models;

namespace JobApi.Services;

public interface IAuthService
{
    Task<Applicant?> RegisterAsync(RegisterApplicantDto request );

    Task<string?> LoginAsync(LoginDto request);
}