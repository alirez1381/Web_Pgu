using JobPortal.Areas.Identity.Data;
using JobPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{

    public class SeekerController : Controller
    {
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public SeekerController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Dashboard()
        {
            ApplicationUser user = await _userManager.GetUserAsync(User);
            if (user == null) { return Unauthorized(); }

            List<FavoriteJob> favoriteJobs = _db.FavoriteJobs.Where(u=>u.SeekerId==user.Id).ToList();
            return View(favoriteJobs);  
        }



        [HttpPost]
        public async Task<IActionResult> AddFavorite(int jobId)
        {
            ApplicationUser user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            Job job = await _db.Jobs.FirstOrDefaultAsync(u => u.Id == jobId);

            if (job == null)
            {
                return NotFound();
            }

            
            bool alreadyExists = await _db.FavoriteJobs
                .AnyAsync(f => f.JobId == job.Id && f.SeekerId == user.Id);

            if (!alreadyExists)
            {
                FavoriteJob favoriteJob = new FavoriteJob()
                {
                    JobId = job.Id,
                    SeekerId = user.Id,
                    
                };

                _db.FavoriteJobs.Add(favoriteJob);
                await _db.SaveChangesAsync();
            }

            
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFavorite(int JobId)
        {
            ApplicationUser user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }
            FavoriteJob job = await _db.FavoriteJobs.FirstOrDefaultAsync(u => u.JobId == JobId && u.SeekerId==user.Id);
            if(job == null) { return NotFound(); }
            _db.FavoriteJobs.Remove(job);
            await _db.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

    }
}
