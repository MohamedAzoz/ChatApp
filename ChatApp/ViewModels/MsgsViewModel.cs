using ChatApp.Models;

namespace ChatApp.ViewModels
{
    public class MsgsViewModel
    {
       public List<IGrouping<DateTime , Message>> Messages { get; set; }
       public Friend Friend { get; set; }
        public AppUser AppUser { get; set; }
    }
}
