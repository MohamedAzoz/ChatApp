using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IMessageRepository :IGenericRepository<Message>
    {
        List<Message> GetAllByFriendAndUser(string userId,int friendId);
        List<Message> GetAllByGroupId(int groupId);
        void DeleteAll(List<Message> message);
        List<Message> GetAllMsgByData(int groupId, string userId);
        List<Message> FindAll(Func<Message,bool> func);
    }
}
