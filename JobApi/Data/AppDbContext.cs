namespace JobApi.Data;

using JobApi.Models;
using Microsoft.EntityFrameworkCore;


 public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
        
    }    

    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Applicant> Applicants => Set<Applicant>();

    public DbSet<Application> Applications => Set<Application>();
    public DbSet<Employer> Employers => Set<Employer>(); 
}