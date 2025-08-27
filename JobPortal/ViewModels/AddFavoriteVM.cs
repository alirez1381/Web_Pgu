using JobPortal.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.ViewModels
{
    public class AddFavoriteVM
    {
        public int Id { get; set; }
        public int? JobId { get; set; }
        public string? SeekerId { get; set; }
        
    }
}
