using JobPortal.Areas.Identity.Data;
using JobPortal.Helpers;
using JobPortal.Models;
using JobPortal.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace JobPortal.Controllers
{
    public class AccountController : Controller
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        //jflo hqua dwdk agqb
        public async Task<IActionResult> RegisterConfirm(RegisterViewModel model)
        {
            ApplicationUser user = new ApplicationUser()
            {
                Email = model.Email,
                UserName = model.UserName,
                Firstname = model.Firstname,
                Lastname = model.Lastname,
            };
            IdentityResult result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, model.Role);
                HttpContext.Session.SetString("userid", user.Id);
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container{{font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;padding:20px;border-radius:8px;background-color:#f9f9f9;}}.btn{{display:inline-block;padding:10px 20px;background-color:#007bff;color:white;text-decoration:none;border-radius:5px;margin-top:20px;}}.footer{{font-size:12px;color:#888;margin-top:30px;}}</style></head><body><div class='container'><h2>Welcome to Smart Job Portal!</h2><p>Dear {user.UserName},</p><p>Thank you for registering on our platform. Please confirm your email address by clicking the button below:</p><a href='{link}' class='btn'>Confirm Email</a><p><div class='footer'><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "";

                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "";
                }
                return RedirectToAction("ResendEmail", "Account");
            }
            return RedirectToAction("Register");
        }
        public async Task<ActionResult> UserEmailConfirm(String id, String token)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            var result = await userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                TempData["Message"] = " Your email has been confirmed successfully!";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData["Message"] = " The confirmation link has expired or is invalid. Please request a new one.";
                return RedirectToAction("ResendEmail", "Account");
            }
        }
        public IActionResult ResendEmail()
        {

            return View();
        }
        public async Task<IActionResult> ResendEmailConfirm()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Message"] = "Session expired. Please register again.";
                return RedirectToAction("Register");
            }
            ApplicationUser user = await userManager.FindByIdAsync(userId);
            if (user == null || user.EmailConfirmed)
            {
                TempData["Message"] = "User not found or already confirmed.";
                return RedirectToAction("Login");
            }
            else
            {
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container{{font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;padding:20px;border-radius:8px;background-color:#f9f9f9;}}.btn{{display:inline-block;padding:10px 20px;background-color:#007bff;color:white;text-decoration:none;border-radius:5px;margin-top:20px;}}.footer{{font-size:12px;color:#888;margin-top:30px;}}</style></head><body><div class='container'><h2>Welcome to Smart Job Portal!</h2><p>Dear {user.UserName},</p><p>Thank you for registering on our platform. Please confirm your email address by clicking the button below:</p><a href='{link}' class='btn'>Confirm Email</a><p><div class='footer'><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "Verification email sent!";
                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmail", "Account");

            }
        }
        public IActionResult Login()
        {
            return View();
        }
        public async Task<IActionResult> LoginConfirm(LoginViewModel model)
        {
            var user = await userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                TempData["Message"] = "User not found.";
                return RedirectToAction("Login");
            }

            var result = await signInManager.PasswordSignInAsync(user, model.Password, false, false);
            if (result.Succeeded)
            {
                var roles = await userManager.GetRolesAsync(user);

                if (roles.Contains("Employer"))
                {
                    return RedirectToAction("Dashboared", "Employer");
                }
                else if (roles.Contains("Seeker"))
                {
                    return RedirectToAction("Dashboard", "Seeker");
                }
                else if (roles.Contains("admins"))
                {
                    return RedirectToAction("Dashboard", "admin");
                }

                
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["Message"] = "Incorrect username or password.";
                return RedirectToAction("Login");
            }
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }
        public async Task<IActionResult> ForgetPasswordLv2(string email)
        {
            ApplicationUser user = await userManager.FindByEmailAsync(email);
            if (user != null)
            {
                string token = await userManager.GeneratePasswordResetTokenAsync(user);
                MailMessage mailmessage = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mailmessage.Subject = "Reset Password";
                mailmessage.IsBodyHtml = true;
                string? Link = Url.Action("ResetPasswordLvlThree", "Account", new { id = user.Id, Token = token }, "https");
                mailmessage.Body = $@"<html><head><style>.container {{ font-family: Arial, sans-serif;max-width: 600px;margin: auto;border: 1px solid #ddd;padding: 20px;border-radius: 8px; background-color: #f9f9f9; }}.btn {{ display: inline-block; padding: 10px 20px; background-color: #28a745;color: white;text-decoration: none; border-radius: 5px;margin-top: 20px;}} .footer {{font-size: 12px;color: #888;margin-top: 30px;}}</style></head><body><div class='container'><h2>Password Reset Request</h2><p>Dear {user.UserName},</p><p>We received a request to reset your password for your account on <strong>Smart Job Portal</strong>.</p><p>Please click the button below to reset your password. This link will expire in 10 minutes for security purposes.</p><a href='{Link}' class='btn'>Reset Password</a><p>If the button doesn't work, you can also copy and paste the following link into your browser:</p><p><a href='{Link}'>{Link}</a></p><div class='footer'><p>If you didn't request a password reset, you can safely ignore this email.</p><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                ;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "fzpm mtix izhe jzhz");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mailmessage);
                    TempData["message"] = "Verification email sent!";
                }
                catch (Exception ex)
                {
                    TempData["message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmailForgetPass", "Account");
            }
            return RedirectToAction("ResetPasswordLvOne");
        }
        public IActionResult ForgetPasswordLv3(string id,string token) 
        {
            HttpContext.Session.SetString("token", token);
            HttpContext.Session.SetString("id", id);
            return View(); 
        }
        public async Task<IActionResult> ForgetPasswordLv4(RestPasswordViewModel model)
        {
            var token=HttpContext.Session.GetString("token");
            var id=HttpContext.Session.GetString("id");
            ApplicationUser user=await userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["Message"] = "User not found.";
                return RedirectToAction("ForgetPassword", "Account");
            }
            IdentityResult result=await userManager.ResetPasswordAsync(user, token,model.Password);
            if (result.Succeeded)
            {
                TempData["message"] = "Password reset successful. You may now log in.";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData["message"] = "Unable to reset password. Please ensure your reset link is valid and try again.";
                return RedirectToAction("Login", "Account");
            }
            return View();
        }
        public IActionResult ResendEmailForgetPass()
        {
            return View();
        }
        public async Task<IActionResult> ResendEmailForgetPassConfirm()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Message"] = "Session expired. Please register again.";
                return RedirectToAction("Register");
            }
            ApplicationUser user = await userManager.FindByIdAsync(userId);
            if (user == null || user.EmailConfirmed)
            {
                TempData["Message"] = "User not found or already confirmed.";
                return RedirectToAction("Login");
            }
            else
            {
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GeneratePasswordResetTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container {{ font-family: Arial, sans-serif;max-width: 600px;margin: auto;border: 1px solid #ddd;padding: 20px;border-radius: 8px; background-color: #f9f9f9; }}.btn {{ display: inline-block; padding: 10px 20px; background-color: #28a745;color: white;text-decoration: none; border-radius: 5px;margin-top: 20px;}} .footer {{font-size: 12px;color: #888;margin-top: 30px;}}</style></head><body><div class='container'><h2>Password Reset Request</h2><p>Dear {user.UserName},</p><p>We received a request to reset your password for your account on <strong>Smart Job Portal</strong>.</p><p>Please click the button below to reset your password. This link will expire in 10 minutes for security purposes.</p><a href='{link}' class='btn'>Reset Password</a><p>If the button doesn't work, you can also copy and paste the following link into your browser:</p><p><a href='{link}'>{link}</a></p><div class='footer'><p>If you didn't request a password reset, you can safely ignore this email.</p><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                ;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "Verification email sent!";
                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmailForgetPass", "Account");
            }
        }
    }
}
