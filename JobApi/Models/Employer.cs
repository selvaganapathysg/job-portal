namespace JobApi.Models;

public class Employer
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Website { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Role { get; set; } = "Employer";
}