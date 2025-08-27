using JobPortal.Areas.Identity.Data;

public class JobApplication
{
    public int Id { get; set; }

    // فایل رزومه بهتره فقط مسیر ذخیره بشه
    public string ResumePath { get; set; }
    public string CoverLetter { get; set; }
    public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

    // ارتباط با Job
    public int JobId { get; set; }
    public Job Job { get; set; }

    // ارتباط با Seeker
    public string? JobSeekerId { get; set; }
    public ApplicationUser? JobSeeker { get; set; }

    /*public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;*/
}
