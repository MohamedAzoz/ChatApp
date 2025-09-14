using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IUserGroupsRepository : IGenericRepository<UserGroup>
    {
        public UserGroup GetByNameGroup(string group, string UserId);
        UserGroup GetByUserName(string group, string UserId, string name);
        List<UserGroup> GetAllByGroupId(int groupId);
        public void DeleteAll(List<UserGroup> userGroups);

    }
}
