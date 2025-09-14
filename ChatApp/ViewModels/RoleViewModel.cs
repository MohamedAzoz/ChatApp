using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class RoleViewModel
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string RoleName { get; set; }
    }
}
