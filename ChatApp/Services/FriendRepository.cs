using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class FriendRepository : GenericRepository<Friend>, IFriendRepository
    {
        private readonly AppDbContext context;

        public FriendRepository(AppDbContext _context) : base(_context)
        {
            context = _context;
        }

        public IEnumerable<Friend> GetAllFriends(string userId)
        {
            return context.Friends.Include(m=>m.Messages).Where(x=>x.UserId==userId&& x.Messages.Any()).ToList();
        }
        

        public Friend GetByUserName(string username)
        {
            var item = context.Friends.FirstOrDefault(x => x.UserName == username);
            return ((item != null) ? item : null)!;
        }
    }
}
