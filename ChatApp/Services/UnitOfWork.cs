using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;

namespace ChatApp.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UnitOfWork(AppDbContext _context, IHttpContextAccessor httpContextAccessor)
        {
            context = _context;
            this.httpContextAccessor = httpContextAccessor;
            Users = new UserRepository(_context, httpContextAccessor);
            Messages = new MessageRepository(_context);
            Groups = new GroupRepository(_context);
            GroupUsers = new UserGroupsRepository(_context);
            Connections = new ConnectionsUserRepository(_context);
            Friends = new FriendRepository(_context);
        }

        public IUserRepository Users { get; private set; }
        public IMessageRepository Messages { get; private set; }
        public IFriendRepository Friends { get; private set; }
        public IGroupRepository Groups { get; private set; }

        public IUserGroupsRepository GroupUsers { get; private set; }

        public IConnectionsUserRepository Connections { get; private set; }


        public int Compelete()
        {
           return context.SaveChanges();
        }
    }
}
