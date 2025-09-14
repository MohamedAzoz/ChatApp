using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class GroupRepository : GenericRepository<Group>, IGroupRepository
    {
        private readonly AppDbContext context;

        public GroupRepository(AppDbContext _context) : base(_context)
        {
            context = _context;
        }

        public Group GetByJoinId(string joinId)
        {
            return context.Groups.FirstOrDefault(x=>x.JoinId==joinId);
        }
        public Group GetByName(string name)
        {
            return context.Groups.Include(x=>x.Users).FirstOrDefault(x=>x.Name==name);
        }
    }
}
