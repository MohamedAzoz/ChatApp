using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class MessageRepository : GenericRepository<Message>, IMessageRepository
    {
        private readonly AppDbContext context;

        public MessageRepository(AppDbContext _context) : base(_context)
        {
            context = _context;
        }

        public void DeleteAll(List<Message> message)
        {
            context.Messages.RemoveRange(message);
        }

        public List<Message> GetAllByFriendAndUser(string userId,int friendId)
        {
            return context.Messages.Where(x=>x.UserId==userId && x.FriendId==friendId).ToList();
        }

        public List<Message> GetAllByGroupId(int groupId)
        {
             //var UserGroupId= context.UserGroups.FirstOrDefault(x => x.GroupId == groupId)!.Id;
            return context.Messages
                .Where(m => m.UserGroup.GroupId == groupId)
                .Include(m => m.User) // جلب بيانات صاحب الرسالة
                .ToList();
        }
        public List<Message> GetAllMsgByData(int groupId,string userId)
        {
             //var UserGroupId= context.UserGroups.FirstOrDefault(x => x.GroupId == groupId)!.Id;
            return context.Messages
                .Where(m => m.UserGroup.GroupId == groupId&&m.UserId == userId)
                .ToList();
        }

        public List<Message> FindAll(Func<Message, bool> func)
        {
            return context.Messages.Where(func).ToList();
        }
    }
}
