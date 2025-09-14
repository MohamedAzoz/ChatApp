using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.ViewModels
{
    public class UserVM
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [DataType(DataType.Password)] 
        public string Password { get; set; }
        public string Email { get; set; }
        [StringLength(11)]
        [Display(Name = "Phone Number")]
        [Remote(action: "CheckPhoneNumber", controller: "Account", ErrorMessage = "PhoneNumber Most be Unique")]
        public string PhoneNumber { get; set; }
    
    }
}
