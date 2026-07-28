namespace JobApi.Models;

public class Application
{
    public int Id { get; set; }

    public Guid ApplicantId { get; set; }

    public int JobId { get; set; }

    public DateTime AppliedOn { get; set; }

    public string Status { get; set; } = "Pending";
}