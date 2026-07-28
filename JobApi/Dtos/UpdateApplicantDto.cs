namespace JobApi.Dtos;

public class UpdateApplicantDto
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string ResumeUrl { get; set; } = string.Empty;
}