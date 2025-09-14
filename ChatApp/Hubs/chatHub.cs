using ChatApp.Interfaces;
using Microsoft.AspNetCore.SignalR;
using ChatApp.Models;

namespace ChatApp.Hubs
{
    public class chatHub :Hub
    {
        private readonly IUserRepository userRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IConnectionsUserRepository connections;

        public chatHub(IUserRepository userRepository,IUnitOfWork unitOfWork, IConnectionsUserRepository connections)
        {
            this.userRepository = userRepository;
            this.unitOfWork = unitOfWork;
            this.connections = connections;
        }
     
        public Message Save(string username, string msg)
        {
            Message message = new Message()
            {
                Status = 0,
                Content = msg,
                Created = DateTime.Now,
                UserId = unitOfWork.Users.GetCerrentUser().Id,
                FriendId = unitOfWork.Friends.GetByUserName(username).Id
            };
            unitOfWork.Messages.Add(message);
            unitOfWork.Compelete();
            return message;
        }

        public async Task online(string username)
        {
            var user = unitOfWork.Users.GetByUserName(username);
            bool IsOnLine = false;
            if (user != null && !string.IsNullOrEmpty(user.Id))
            {
                var connection = unitOfWork.Connections.GetConnectionsUser(user.Id);
                if (connection != null && !string.IsNullOrEmpty(connection.ConnectionId))
                { IsOnLine = true; }
            }
            await Clients.Caller.SendAsync("onlinemeber", IsOnLine);
        }

        public async Task send(string username, string msg)
        {
            var me = unitOfWork.Users.GetCerrentUser();
            var friend = unitOfWork.Users.GetByUserName(username);
            if (friend == null) return;

            Message message=Save(username, msg);

            var targetConn = unitOfWork.Connections.GetConnectionsUser(friend.Id)?.ConnectionId;
            if (!string.IsNullOrEmpty(targetConn))
                await Clients.Client(targetConn).SendAsync("sendmsg", message.Content, message.Created.ToString("t"));

            // Echo للمرسل
            await Clients.Caller.SendAsync("usermsg", message.Content, message.Created.ToString("t"));
        }

        public async Task addgroup(string groupname)
        {
            // add to group
            await Groups.AddToGroupAsync(Context.ConnectionId, groupname);

        }
        public async Task joingroup(string joinid)
        {
            var group=unitOfWork.Groups.GetByJoinId(joinid);
            var groupname = group.Name;

            var user=unitOfWork.Users.GetCerrentUser();
            var name = user.UserName;

            // add to group
            await Groups.AddToGroupAsync(Context.ConnectionId, groupname);

            bool IsJoined = unitOfWork.GroupUsers.GetAll().Any(x=>x.UserId==user.Id&&x.GroupId==group.Id);
            if (!IsJoined)
            {
                
            // broudcast
            //await Clients.OthersInGroup(groupname).SendAsync("join", name, groupname);
            // ===========   OR   ==========

            await Clients.GroupExcept(groupname,Context.ConnectionId).SendAsync("join",name,groupname);
            
            await Clients.Caller.SendAsync("member", groupname);
            }
        }

        public Message SaveMsgGroup(string groupName, AppUser user, string msg)
        {

            var userGroup = unitOfWork.GroupUsers.GetByNameGroup(groupName, user.Id);

            if (userGroup == null)
                throw new Exception("User is not a member of this group");

            Message message = new Message()
            {
                Status = 0,
                Content = msg,
                Created = DateTime.Now,
                UserId = user.Id,
                UserGroupId = userGroup.Id
            };

            unitOfWork.Messages.Add(message);
            unitOfWork.Compelete();
            return message;
        }

       public async Task sendToGroup(string message, string group)
{
    var user = unitOfWork.Users.GetCerrentUser();

    // هنا هيحفظ الرسالة صح
    var savedMessage = SaveMsgGroup(group, user, message);

    await Clients.GroupExcept(group, Context.ConnectionId).SendAsync("groupmsg", user.UserName, savedMessage.Content, savedMessage.Created.ToString("t"));

    await Clients.Caller.SendAsync("usermsg", savedMessage.Content, savedMessage.Created.ToString("t"));
}

        public override Task OnConnectedAsync()
        {
            try
            {
                var user = userRepository.GetCerrentUser();

                if (user.ConnectionsUserId!=null)
                {
                    var conUser = connections.GetConnectionsUser(user.Id);
                    if (conUser!=null)
                    {
                        conUser.ConnectionId = Context.ConnectionId;
                        unitOfWork.Connections.Update(conUser);
                        unitOfWork.Compelete();
                    }
                }
                else
                {
                    ConnectionsUser connection = new ConnectionsUser() { ConnectionId = Context.ConnectionId, UserId = user.Id };
                    unitOfWork.Connections.Add(connection);
                    unitOfWork.Compelete();
                    user.ConnectionsUserId = connection.Id;
                    unitOfWork.Users.Update(user);
                    unitOfWork.Compelete();
                }
            }
            catch { }
            return base.OnConnectedAsync();
        }
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                var user = userRepository.GetCerrentUser();
                if (user.ConnectionsUserId != null)
                {
                    var conUser = connections.GetConnectionsUser(user.Id);
                    unitOfWork.Connections.Delete(conUser);
                    unitOfWork.Compelete();
                    user.ConnectionsUserId = null;
                    unitOfWork.Users.Update(user);
                    unitOfWork.Compelete();
                }

            }
            catch { }
            return base.OnDisconnectedAsync(exception);
        }

    }
}
