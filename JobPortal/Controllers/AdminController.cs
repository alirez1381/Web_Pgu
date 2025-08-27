using JobPortal.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Controllers
{
    public class AdminController : Controller
    {
        RoleManager<IdentityRole> _roleManager;
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public AdminController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }


        public async Task<IActionResult> CreateRoles()
        {
            if (await _roleManager.RoleExistsAsync("admins") == false)
            {
                await _roleManager.CreateAsync(new IdentityRole("admins"));
            }
            ApplicationUser adminuser = await _userManager.FindByNameAsync("admin@gmail.com");
            if (adminuser == null)
            {
                adminuser = new ApplicationUser
                {
                    UserName = "admin@gmail.com",
                    Firstname = "ادمین",
                    Lastname = "",
                    EmailConfirmed = true,
                    Email = "admin@gmail.com",
                    
                };
                await _userManager.CreateAsync(adminuser, "@liAli1381");
                if (await _userManager.IsInRoleAsync(adminuser, "admins") == false)
                {
                    await _userManager.AddToRoleAsync(adminuser, "admins");
                }
            }
            return View();

        }

        public async Task<IActionResult> Dashboard(string search, string roleFilter = "all")
        {
            var users = _userManager.Users.ToList();
            var userList = new List<UsersVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new UsersVM
                {
                    id = user.Id,
                    email = user.Email,
                    Firstname = user.Firstname,
                    Lastname = user.Lastname,
                    Roles = roles.ToList(),
                    IsLocked = await _userManager.IsLockedOutAsync(user)
                });
            }

           
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                userList = userList.Where(u =>
                    (u.Firstname != null && u.Firstname.ToLower().Contains(search)) ||
                    (u.Lastname != null && u.Lastname.ToLower().Contains(search)) ||
                    (u.email != null && u.email.ToLower().Contains(search))
                ).ToList();
            }

            
            if (!string.IsNullOrEmpty(roleFilter) && roleFilter != "all")
            {
                userList = userList
                    .Where(u => u.Roles.Any(r => r.Equals(roleFilter, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            return View(userList);
        }



        public async Task<IActionResult> BlockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();


            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            TempData["success"] = "کاربر با موفقیت مسدود شد";

            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> UnblockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();


            await _userManager.SetLockoutEndDateAsync(user, null);
            TempData["success"] = "کاربر با موفقیت رفع مسدود شد";

            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> JobList(string status)
        {
            
            var jobs = _db.Jobs.Include(j => j.Employer).AsQueryable();

           
            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                switch (status)
                {
                    case SD.StatusPending: // "Pending"
                        jobs = jobs.Where(j => j.Status == SD.StatusPending);
                        break;

                    case SD.StatusApproved: // "Approved"
                        jobs = jobs.Where(j => j.Status == SD.StatusApproved);
                        break;

                    case SD.StatusCancelled: // "Cancelled"
                        jobs = jobs.Where(j => j.Status == SD.StatusCancelled);
                        break;
                }
            }

            var jobList = await jobs.ToListAsync();

            return View(jobList);
        }


        [HttpPost]
        public async Task<IActionResult> ChangeJobStatus(int id, string status)
        {
            var job = await _db.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            
            if (status != SD.StatusPending && status != SD.StatusApproved && status != SD.StatusCancelled)
            {
                //temp
                return BadRequest("Invalid status");
            }

            job.Status = status;
            await _db.SaveChangesAsync();
            //temp

           
            return RedirectToAction("JobList");
        }




    }
}

