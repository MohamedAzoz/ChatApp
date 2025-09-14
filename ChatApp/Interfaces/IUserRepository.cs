using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IUserRepository :IGenericRepository<AppUser>
    {
        AppUser GetByPhone(string phone);
        AppUser GetByUserName(string username);
        public AppUser GetCerrentUser();
        public IEnumerable<Group> Groups(string userId);
        //public UserGroup GetByGroupName(string group);
    }
}
