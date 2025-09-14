using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IFriendRepository: IGenericRepository<Friend>
    {
        Friend GetByUserName(string username);
        IEnumerable<Friend> GetAllFriends(string userId);

    }
}
