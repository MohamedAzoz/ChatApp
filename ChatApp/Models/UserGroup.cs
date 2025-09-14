using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class UserGroup
    {
        public int Id { get; set; }
        [ForeignKey("Group")]
        public int? GroupId { get; set; }
        public Group? Group { get; set; }
        [ForeignKey("AppUser")]
        public string UserId { get; set; }
        public AppUser? User { get; set; }
        public List<Message>? Message { get; set; }
    }
}
