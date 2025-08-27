using System.ComponentModel.DataAnnotations;

namespace JobPortal.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نام کاربری رو وارد نمایید")]
        [EmailAddress(ErrorMessage = "فرمت خرابه")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "خالو رمزت خراوه")]
        [Required(ErrorMessage = "رمز رو وارد نمایید")]
        [DataType(DataType.Password)]
        public string RePassword { get; set; }
        public string Email { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Role { get; set; }
    }
}
