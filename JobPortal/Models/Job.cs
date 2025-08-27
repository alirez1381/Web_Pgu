using JobPortal;
using JobPortal.Areas.Identity.Data;
using JobPortal.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class Job
{
    public int Id { get; set; }

    // مشخصات اصلی
    public string Title { get; set; }
    public string Description { get; set; }
    public JobTypeEnum JobType { get; set; }
    public string Location { get; set; }
    public string Skills { get; set; }
    public float MinSalary { get; set; }
    public string Status { get; set; } = SD.StatusPending;
    public float MaxSalary { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public ExperienceLevel experiencelevel { get; set; } // Junior, Mid, Senior...
    public string Website { get; set; }
    public string Email { get; set; }
    public string CompanyName { get; set; }
    public CompanyStutusEnum CompanyStutus { get; set; }

    // لوگو بهتره مسیر فایل یا URL باشه نه باینری در DB
    public byte[]? jobImage { get; set; }

    // Employer
    public string? EmployerId { get; set; }
    [ForeignKey("EmployerId")]
    public ApplicationUser? Employer { get; set; }

    // Applications
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();



    public enum JobTypeEnum
    {
        FullTime,
        PartTime,
        Contract,
        Remote
    }

    public enum ExperienceLevel
    {
        Junior,
        Mid,
        Senior

    }
    public enum CompanyStutusEnum
    {
        Active,
        Expired
    }

}
