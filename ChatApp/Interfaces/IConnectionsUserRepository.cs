using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IConnectionsUserRepository :IGenericRepository<ConnectionsUser>
    {
        ConnectionsUser GetConnectionsUser(string UserId);
    }
}
