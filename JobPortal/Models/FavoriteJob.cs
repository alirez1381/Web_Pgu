using JobPortal.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.Models
{
    public class FavoriteJob
    {
        public int Id { get; set; }
        
        public int? JobId { get; set; }
        [ForeignKey("JobId")]
        public Job? Job { get; set; }

        public string? SeekerId { get; set; }
        [ForeignKey("SeekerId")]
        public ApplicationUser? Seeker {  get; set; }

    }
}
