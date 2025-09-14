using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class AppUser : IdentityUser
    {
        [ForeignKey("ConnectionsUser")]
        public int? ConnectionsUserId { get; set; }
        public ConnectionsUser? ConnectionsUser { get; set; }
        public List<Friend>? Friends { get; set; }
        public List<Message>? Messages { get; set; }
        public List<UserGroup>? Groups { get; set; }
    }
}
