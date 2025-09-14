using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class ConnectionsUser
    {
        [Required]
        public int Id { get; set; }
        public string ConnectionId { get; set; } = null!;
        [ForeignKey("AppUser")]
        public string UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
