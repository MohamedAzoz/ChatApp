using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class UserRepository : GenericRepository<AppUser>, IUserRepository
    {
        private readonly AppDbContext context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UserRepository(AppDbContext _context, IHttpContextAccessor httpContextAccessor) : base(_context)
        {
            context = _context;
            this.httpContextAccessor = httpContextAccessor;
        }
        public AppUser GetById(string Id)
        {
            return context.Users.FirstOrDefault(x=>x.Id == Id)!;
        }
        public AppUser GetCerrentUser()
        {
            var name = httpContextAccessor.HttpContext!.User.Identity!.Name;
            return context.Users.FirstOrDefault(x => x.UserName == name)!;
        }
        public AppUser GetByPhone(string phone)
        {
            var item = context.Users.FirstOrDefault(x=>x.PhoneNumber==phone);
            return item;
            
        }

        public AppUser GetByUserName(string username)
        {
            var item = context.Users.FirstOrDefault(x => x.UserName == username);
            return item;
        }

        public IEnumerable<Group> Groups(string userId)
        {
            
            var groupsUser = context.UserGroups
                .Where(c => c.UserId == userId)
                .Include(c => c.Group)
                .Select(c => c.Group)
                .ToList();
            var groupMg=context.Groups.Where(x=>x.SupervisorName == GetById(userId).UserName).ToList();
            var groups=groupMg.Concat(groupsUser).Distinct().AsQueryable().ToList();
            return groups;
        }
        //public UserGroup GetByGroupName(string group)
        //{
        //    var name = httpContextAccessor.HttpContext!.User.Identity!.Name;
        //    var user=context.Users.Include(x => x.Groups).FirstOrDefault(x => x.UserName == name)!;
        //    return user.Groups!.FirstOrDefault(g=>g.Group!.Name==group)!;
        //}
    }
}
