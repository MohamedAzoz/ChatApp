using System.ComponentModel.DataAnnotations.Schema;

namespace ChatApp.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime? Updated { get; set; }
        public MessageStatus Status { get; set; } = MessageStatus.Sent;

        [ForeignKey("Friend")]
        public int? FriendId { get; set; }
        public Friend? Friend { get; set; }

        [ForeignKey("AppUser")]
        public string UserId { get; set; }
        public AppUser? User { get; set; }

        [ForeignKey("UserGroup")]
        public int? UserGroupId { get; set; }
        public UserGroup? UserGroup { get; set; }

    }
}
