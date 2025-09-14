using ChatApp.Models;

namespace ChatApp.Interfaces
{
    public interface IGroupRepository : IGenericRepository<Group>
    {
        Group GetByJoinId(string joinId);
        public Group GetByName(string name);
    }
}
