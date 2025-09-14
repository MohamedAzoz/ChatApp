using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class UserVMLogin
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
