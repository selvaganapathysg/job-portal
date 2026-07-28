using JobApi.Dtos;
using JobApi.Models;

namespace JobApi.Services;


public interface IEmployerAuthService
{
    
    Task<Employer?> RegisterAsync(RegisterEmployerDto request);

    Task<string?> LoginAsync(LoginEmployerDto request);
}