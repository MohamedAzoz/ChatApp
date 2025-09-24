using AutoMapper;
using ChatApp.Models;
using ChatApp.ViewModels;

namespace ChatApp.Automapper
{
    public class AutomapperProfile :Profile
    {
        public AutomapperProfile()
        {
            CreateMap<UserVM, AppUser>()
                .ForMember(dis=>dis.PasswordHash,src=>src.MapFrom(s=>s.Password))
                .ReverseMap();
            CreateMap<FriendVM, Friend>()
                .ReverseMap();
        }
    }
}
