using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class Friend
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [StringLength(11)]
        [Remote(action: "CheckPhoneNumber", controller: "Friend", ErrorMessage = "PhoneNumber Not Found")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
        public List<Message>? Messages { get; set; }
        [ForeignKey("AppUser")]
        public string UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
