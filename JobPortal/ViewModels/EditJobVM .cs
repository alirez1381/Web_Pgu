using System.ComponentModel.DataAnnotations;
using static Job;

namespace JobPortal.ViewModels
{
    public class EditJobVM
    {
        public int Id { get; set; }

       
        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Job description is required")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Job type is required")]

        public JobTypeEnum JobType { get; set; }  

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Skills are required")]
        public string Skills { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum salary must be greater than or equal to 0")]
        public float MinSalary { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Maximum salary must be greater than 0")]
        public float MaxSalary { get; set; }

        public DateTime Created { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Experience level is required")]
        public ExperienceLevel experiencelevel { get; set; }

        [Url(ErrorMessage = "Invalid website URL")]
        public string Website { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        public string CompanyName { get; set; }
        public CompanyStutusEnum CompanyStutus { get; set; }

        public string? EmployerId { get; set; }
       


        public IFormFile? JobImage { get; set; }
    }
}
