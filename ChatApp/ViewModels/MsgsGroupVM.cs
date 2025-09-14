using ChatApp.Models;

namespace ChatApp.ViewModels
{
    public class MsgsGroupVM
    {
        public List<IGrouping<DateTime, Message>> Messages { get; set; }
        public Group Group { get; set; }
        public AppUser User { get; set; }

    }
}
