using ChatApp.Context;
using ChatApp.Interfaces;
using ChatApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class UserGroupsRepository : GenericRepository<UserGroup>, IUserGroupsRepository
    {
        private readonly AppDbContext context;

        public UserGroupsRepository(AppDbContext _context) : base(_context)
        {
            context = _context;
        }

        public UserGroup GetByNameGroup(string group, string UserId)
        {
            var UserGroups = context.UserGroups.FirstOrDefault(x=>x.UserId==UserId&&x.Group.Name==group);
            return UserGroups;
        }
        public UserGroup GetByUserName(string group, string UserId, string name)
        {
            var UserGroups = context.UserGroups.FirstOrDefault(x=>(x.Group.Name==group && x.UserId == UserId) 
                                    || (x.Group.Name == group && x.Group.SupervisorName==name));
            return UserGroups;
        }

        public List<UserGroup> GetAllByGroupId(int groupId)
        {
            //var UserGroupId= context.UserGroups.FirstOrDefault(x => x.GroupId == groupId)!.Id;
            return context.UserGroups
                .Where(m => m.GroupId == groupId)
                .Include(m => m.User) // جلب بيانات صاحب الرسالة
                .ToList();
        }
        public void DeleteAll(List<UserGroup> userGroups)
        {
            context.UserGroups.RemoveRange(userGroups);
        }

    }
}
