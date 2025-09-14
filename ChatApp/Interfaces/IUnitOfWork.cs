using ChatApp.Models;
using ChatApp.Services;

namespace ChatApp.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IMessageRepository Messages { get; }
        IFriendRepository Friends { get; }
        IGroupRepository Groups { get; }
        IUserGroupsRepository GroupUsers { get; }
        IConnectionsUserRepository Connections { get; }

        int Compelete();
    }
}
