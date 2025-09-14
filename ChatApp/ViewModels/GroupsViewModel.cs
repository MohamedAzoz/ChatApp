using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class GroupsViewModel
    {
        [Required]
        [MaxLength(25)]
        [MinLength(2)]
        public string Name { get; set; }
    }
}
