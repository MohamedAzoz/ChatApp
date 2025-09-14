using ChatApp.Hubs;
using ChatApp.Interfaces;
using ChatApp.Models;
using ChatApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Controllers
{
    public class GroupController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        public GroupController(IUnitOfWork _unitOfWork)
        { unitOfWork = _unitOfWork; }
       
        [HttpGet]
        public IActionResult Groups()
        {
            var userId = unitOfWork.Users.GetCerrentUser().Id;

            var groups = unitOfWork.Users.Groups(userId).ToList();
           return View("Groups", groups);
        }

        [HttpGet]
        public IActionResult Create()
        { 
            return View("Create"); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GroupsViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                Group group = new Group()
                {
                    Name=model.Name,
                    JoinId=Guid.NewGuid().ToString(),
                     SupervisorName=unitOfWork.Users.GetCerrentUser().UserName!
                };
                UserGroup userGroup = new UserGroup()
                { 
                    Group=group,
                    GroupId=group.Id,
                    User= unitOfWork.Users.GetCerrentUser(),
                    UserId = unitOfWork.Users.GetCerrentUser().Id 
                };
                unitOfWork.GroupUsers.Add(userGroup);
                group.Users.Add(userGroup);
                unitOfWork.Groups.Add(group);
                unitOfWork.Compelete();
                ViewBag.JoinId=group.JoinId;
                //return RedirectToAction("Create");
            }
            return View("Create", model);
        }

        [HttpGet]
        public IActionResult DeleteGroups(int id)
        {
            var group = unitOfWork.Groups.GetById(id);
            var user = unitOfWork.Users.GetCerrentUser();

            if (group == null)
                return NotFound();

            if (group.SupervisorName != user.UserName)
            {
                var userGroup = unitOfWork.GroupUsers.GetByNameGroup(group.Name, user.Id);
                if (userGroup != null)
                {
                    var Msgs = unitOfWork.Messages.GetAllMsgByData(id,user.Id);
                    unitOfWork.Messages.DeleteAll(Msgs);
                    unitOfWork.Compelete();

                    unitOfWork.GroupUsers.Delete(userGroup);
                    unitOfWork.Compelete();
                }

                return RedirectToAction("Groups");
            }

            var msgs=unitOfWork.Messages.GetAllByGroupId(id); 
            unitOfWork.Messages.DeleteAll(msgs);    
            unitOfWork.Compelete();

            var userGroups=unitOfWork.GroupUsers.GetAllByGroupId(id);
            unitOfWork.GroupUsers.DeleteAll(userGroups);
            unitOfWork.Compelete();

            unitOfWork.Groups.Delete(group);
            unitOfWork.Compelete();

            return RedirectToAction("Groups");
        }



        [HttpGet]
        public IActionResult Join()
        { 
            return View("Join"); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Join(JoinGroupVM model)
        {
            if (!string.IsNullOrEmpty(model.JoinId))
            {
                Group group =unitOfWork.Groups.GetByJoinId(model.JoinId);
                UserGroup userGroup = new UserGroup() { Group=group, GroupId=group.Id, User= unitOfWork.Users.GetCerrentUser(), UserId= unitOfWork.Users.GetCerrentUser().Id};
                unitOfWork.GroupUsers.Add(userGroup);
                group.Users.Add(userGroup);
                unitOfWork.Groups.Update(group);
                unitOfWork.Compelete();
                ViewBag.IsJoin=true;
                return RedirectToAction("Group", "Chat",model);
            }
            return View("Join", model);
        }
        

    }
}
