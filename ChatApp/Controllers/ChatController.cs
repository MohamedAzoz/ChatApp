using ChatApp.Hubs;
using ChatApp.Interfaces;
using ChatApp.Models;
using ChatApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Controllers
{
    public class ChatController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IHubContext<chatHub> hub;

        public ChatController(IUnitOfWork _unitOfWork, IHubContext<chatHub> _hub)
        {
            unitOfWork = _unitOfWork;
            hub = _hub;
        }
        /// <summary>
        /// Displays a list of friends associated with the current user.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that renders the "Index" view with a collection of friends belonging to the
        /// current user.</returns>
        [HttpGet]
        public IActionResult Index(int id)
        {
            var friend = unitOfWork.Friends.GetById(id);
            var Message1 = unitOfWork.Messages.GetAllByFriendAndUser(friend.UserId, id);
            var Message2 = unitOfWork.Messages.GetAllByFriendAndUser(unitOfWork.Users.GetByUserName(friend.UserName).Id, unitOfWork.Friends.GetByUserName(unitOfWork.Users.GetCerrentUser().UserName!).Id).ToList();
            Message1.AddRange(Message2);
            var messages = Message1.OrderBy(x => x.Created).GroupBy(x => x.Created.Date).ToList();
            //var msgList=messages.GroupBy(x=>x.Created.Day).ToList();
            MsgsViewModel msgsView = new MsgsViewModel() { Friend = friend, Messages = messages, AppUser = unitOfWork.Users.GetCerrentUser() };
            return View("Index", msgsView);
        }

        [HttpGet]
        public IActionResult Group(string joinId)
        {
            var group = unitOfWork.Groups.GetByJoinId(joinId);
            var Msgs = unitOfWork.Messages.GetAllByGroupId(group.Id);
            var messages=Msgs.OrderBy(x => x.Created).GroupBy(x => x.Created.Date).ToList();
            MsgsGroupVM groupVM = new MsgsGroupVM() { Messages=messages, Group=group, User=unitOfWork.Users.GetCerrentUser()};
            return View("Group", groupVM);
        }


    }
}
