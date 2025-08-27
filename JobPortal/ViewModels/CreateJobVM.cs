using static Job;

namespace JobPortal.ViewModels
{
    public class CreateJobVM
    {
        public int Id { get; set; }

        // مشخصات اصلی
        public string Title { get; set; }
        public string? Description { get; set; }
        public JobTypeEnum JobType { get; set; }   // تغییر داده شد
    
        public string Location { get; set; }
        public string Skills { get; set; }
        public float MinSalary { get; set; }
        public float MaxSalary { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public ExperienceLevel experiencelevel { get; set; }
        public string Website { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
        public CompanyStutusEnum CompanyStutus { get; set; }
        public string? EmployerId { get; set; }
        public IFormFile JobImage { get; set; }
    }
}
