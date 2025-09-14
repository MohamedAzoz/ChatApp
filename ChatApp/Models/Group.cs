namespace ChatApp.Models
{
    public class Group
    {
        public int Id { get; set; }
        
        public string JoinId { get; set; } = null!;
        public string SupervisorName { get; set; }
        public string Name { get; set; } = null!;

        public List<UserGroup>? Users { get; set; }
    }
}
