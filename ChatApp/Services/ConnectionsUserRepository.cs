using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;

namespace ChatApp.Services
{
    public class ConnectionsUserRepository : GenericRepository<ConnectionsUser>, IConnectionsUserRepository
    {
        private readonly AppDbContext context;

        public ConnectionsUserRepository(AppDbContext _context) : base(_context)
        {
            context = _context;
        }
        /// <summary>
        /// Retrieves the connection details for a specific user based on their user ID.
        /// </summary>
        /// <param name="UserId">The unique identifier of the user whose connection details are to be retrieved. Cannot be null.</param>
        /// <returns>The <see cref="ConnectionsUser"/> object representing the user's connection details,  or <see
        /// langword="null"/> if no connection is found for the specified user ID.</returns>
        public ConnectionsUser GetConnectionsUser(string UserId)
        {
           return  context.Connections.FirstOrDefault(x=>x.UserId==UserId)!;
        }
    }
}
