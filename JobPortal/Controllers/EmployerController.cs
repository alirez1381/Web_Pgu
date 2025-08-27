using Microsoft.AspNetCore.Mvc;
using JobPortal.ViewModels;
using JobPortal.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Drawing;

namespace JobPortal.Controllers
{
    public class EmployerController : Controller

    {
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public EmployerController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<IActionResult> Dashboared()
        {
            var UserID = await _userManager.GetUserAsync(User);

            List<Job> Jobs = await _db.Jobs.Where(u => u.EmployerId == UserID.Id).ToListAsync();
            return View(Jobs);
        }
        [HttpGet]
        public IActionResult CreateJob()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> CreateJob(CreateJobVM model)
        {

            var employer = await _userManager.GetUserAsync(User);
            if (employer == null)
            {
                return RedirectToAction("Account", "login");
            }

            if (ModelState.IsValid)
            {
                Job job = new()
                {
                    Title = model.Title,
                    Description = model.Description,
                    MaxSalary = model.MaxSalary,
                    MinSalary = model.MinSalary,
                    CompanyName = model.CompanyName,
                    Email = model.Email,
                    JobType = model.JobType,
                    Skills = model.Skills,
                    Website = model.Website,
                    EmployerId = employer.Id,
                    Created = DateTime.Now,
                    experiencelevel = model.experiencelevel,
                    Location = model.Location,
                    CompanyStutus= model.CompanyStutus,
                    Status = SD.StatusPending

                };
                if (model.JobImage != null)
                {
                    byte[] b = new byte[model.JobImage.Length];
                    model.JobImage.OpenReadStream().Read(b);
                    job.jobImage = ImageResiza(b, 100, 100); 


                }

                _db.Jobs.Add(job);
                await _db.SaveChangesAsync();
                //temp
            }
            return RedirectToAction("Dashboared");

        }


        byte[] ImageResiza(byte[] imageBytes, int width, int height)
        {
            using var memoryStream = new MemoryStream(imageBytes);
            using var image = Image.FromStream(memoryStream);

          
            int cropSize = Math.Min(image.Width, image.Height);

            
            int cropX = (image.Width - cropSize) / 2;
            int cropY = (image.Height - cropSize) / 2;

            using var croppedBitmap = new Bitmap(cropSize, cropSize);
            using (var g = Graphics.FromImage(croppedBitmap))
            {
                g.DrawImage(image, new Rectangle(0, 0, cropSize, cropSize),
                    new Rectangle(cropX, cropY, cropSize, cropSize),
                    GraphicsUnit.Pixel);
            }

          
            using var resizedBitmap = new Bitmap(croppedBitmap, width, height);
            using var thumbnailStream = new MemoryStream();
            resizedBitmap.Save(thumbnailStream, System.Drawing.Imaging.ImageFormat.Jpeg);

            return thumbnailStream.ToArray();
        }



        [HttpGet]
        public async Task<IActionResult> DeleteJob(int id)
        {
            Job job = await _db.Jobs.FirstOrDefaultAsync(x => x.Id == id);
            return View(job);


        }
        [HttpPost, ActionName("DeleteJob")]
        public async Task<IActionResult> DeleteJobPost(int id)
        {
            Job job = _db.Jobs.FirstOrDefault(u => u.Id == id);
            if (job == null)
            {
                return NotFound();
            }

            _db.Remove(job);
            _db.SaveChanges();
            //temp
            return RedirectToAction("Dashboared");

        }
        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(x => x.Id == id);
            if (job == null) return NotFound();

            var vm = new EditJobVM
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                MaxSalary = job.MaxSalary,
                MinSalary = job.MinSalary,
                CompanyName = job.CompanyName,
                Email = job.Email,
                JobType = job.JobType,
                Skills = job.Skills,
                Website = job.Website,
                experiencelevel = job.experiencelevel,
                Location = job.Location,
                CompanyStutus = job.CompanyStutus,
              





            };

            return View(vm);
    }
    [HttpPost, ActionName("EditJob")]
    public async Task<IActionResult> EditJobPost(EditJobVM model)
    {
            var user = await _userManager.GetUserAsync(User);

        var job = await _db.Jobs.FirstOrDefaultAsync(u => u.Id == model.Id);
        if (job == null) return NotFound();

        if (ModelState.IsValid)
        {
            job.Title = model.Title;
            job.Description = model.Description;
            job.MaxSalary = model.MaxSalary;
            job.MinSalary = model.MinSalary;
            job.CompanyName = model.CompanyName;
            job.Email = model.Email;
            job.JobType = model.JobType;
            job.Skills = model.Skills;
            job.Website = model.Website;
            job.experiencelevel = model.experiencelevel;
            job.Location = model.Location;
            job.EmployerId = user.Id;
            job.CompanyStutus = model.CompanyStutus;


            if (model.JobImage != null)
            {
                using var ms = new MemoryStream();
                await model.JobImage.CopyToAsync(ms);
                job.jobImage = ms.ToArray();
            }

            _db.Jobs.Update(job);
            await _db.SaveChangesAsync();
                //temp
            return RedirectToAction("Dashboared");
        }

        return View(model);
    }


}
}
