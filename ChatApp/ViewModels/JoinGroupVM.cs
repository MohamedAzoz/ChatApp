using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class JoinGroupVM
    {
        [Required]
        [Display(Name = "Join By Id")]
        public string JoinId { get; set; }
    }
}
