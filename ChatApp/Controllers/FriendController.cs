using AutoMapper;
using ChatApp.Interfaces;
using ChatApp.Models;
using ChatApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Controllers
{
    public class FriendController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public FriendController(IUnitOfWork _unitOfWork,IMapper mapper)
        {
            unitOfWork = _unitOfWork;
            this.mapper = mapper;
        }

        // Custome Validation in Client Side when use 3 lib Jquery inside view to use this Method
        public IActionResult CheckPhoneNumber(string PhoneNumber)
        {
            var item = unitOfWork.Users.GetByPhone(PhoneNumber);
            if (item != null)
            {
                return Json(true);
            }

            return Json(false);
        }

        /// <summary>
        /// Displays a list of friends associated with the current user.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that renders the "Index" view with a collection of friends belonging to the
        /// current user.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var userId = unitOfWork.Users.GetCerrentUser().Id;
            var friends = unitOfWork.Friends.GetAll().Where(x => x.UserId == userId).ToList();
            return View("Index", friends);
        }
        /// <summary>
        /// Displays the "Add Friend" view.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that renders the "AddFriend" view.</returns>
        [HttpGet]
        public IActionResult AddFriend()
        {
            return View("AddFriend");
        }


        /// <summary>
        /// Adds a new friend to the current user's friend list.
        /// </summary>
        /// <remarks>This method validates the provided <paramref name="friendVM"/> using the model state.
        /// If the model state is invalid, the user is returned to the "AddFriend" view.</remarks>
        /// <param name="friendVM">The view model containing the friend's details, including their username and phone number.</param>
        /// <returns>A redirection to the "Index" action if the friend is successfully added; otherwise, the "AddFriend" view is
        /// returned with the provided view model.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddFriend(FriendVM friendVM)
        {
            if (ModelState.IsValid)
            {
                Friend friend = mapper.Map<Friend>(friendVM);
                    //new Friend();
                //friend.PhoneNumber = friendVM.PhoneNumber;
                //friend.UserName = friendVM.UserName;
                friend.UserId = unitOfWork.Users.GetCerrentUser().Id;
                unitOfWork.Friends.Add(friend);
                var num = unitOfWork.Compelete();
                if (num != 0)
                {
                    return RedirectToAction("Index");
                }
            }
            return View("AddFriend", friendVM);
        }
        /// <summary>
        /// Deletes a friend entity with the specified identifier and redirects to the index view.
        /// </summary>
        /// <remarks>The specified <paramref name="id"/> must correspond to an existing friend entity. If
        /// the entity does not exist,  the behavior of this method depends on the implementation of the underlying data
        /// access layer.</remarks>
        /// <param name="id">The unique identifier of the friend entity to delete.</param>
        /// <returns>An <see cref="IActionResult"/> that redirects to the "Index" action after the deletion is completed.</returns>
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var friend = unitOfWork.Friends.GetById(id);
            if (friend == null)
                return NotFound();
            var userFriend=unitOfWork.Users.GetByPhone(friend.PhoneNumber);
            // احذف كل الرسائل المرتبطة بهذا الصديق
            var msgs = unitOfWork.Messages.FindAll(m=>(m.FriendId == friend.Id && m.UserId == friend.UserId)||(m.FriendId == id && m.UserId == userFriend.Id));
            if (msgs.Any())
            {
                unitOfWork.Messages.DeleteAll(msgs);
                unitOfWork.Compelete();
            }

            // بعد كده احذف الصديق
            unitOfWork.Friends.Delete(friend);
            unitOfWork.Compelete();

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Chats()
        {
            var userId = unitOfWork.Users.GetCerrentUser().Id;
            var friends = unitOfWork.Friends.GetAllFriends(userId).ToList();
            if (friends.Count > 0)
            {
                return View("Chats", friends);
            }
            return RedirectToAction("Index");
        }

    }
}
