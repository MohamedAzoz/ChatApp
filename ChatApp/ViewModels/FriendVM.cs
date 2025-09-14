using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.ViewModels
{
    public class FriendVM
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [StringLength(11)]
        [Display(Name = "Phone Number")]
        [Remote(action: "CheckPhoneNumber", controller: "Friend", ErrorMessage = "PhoneNumber Not Found")]
        public string PhoneNumber { get; set; }
    }
}
