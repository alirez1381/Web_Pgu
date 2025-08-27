using System.Diagnostics;
using JobPortal.Models;
using Microsoft.AspNetCore.Mvc;
using JobPortal.ViewModels;
using JobPortal.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public HomeController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            List<Job> jobs = _db.Jobs.ToList();
            return View(jobs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel  { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


       
    }
}
