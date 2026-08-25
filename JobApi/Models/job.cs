namespace JobApi.Models;

public class Job
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public string EmploymentType { get; set; } = string.Empty;

    public DateTime ApplicationDeadline { get; set; }

    public bool IsPublished { get; set; }

    public string Category { get; set; } = string.Empty;

    public Guid EmployerId { get; set; }

    public Employer? Employer { get; set; }
}