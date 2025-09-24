using AutoMapper;
using ChatApp.Interfaces;
using ChatApp.Models;
using ChatApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Controllers
{
        public class AccountController : Controller
        {
            private SignInManager<AppUser> signInManager;
            private UserManager<AppUser> userManager;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public AccountController(
            SignInManager<AppUser> _signInManager
            , UserManager<AppUser> _userManager,
            IUnitOfWork unitOfWork, IMapper mapper
                )
            {
                this.signInManager = _signInManager;
                this.userManager = _userManager;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public IActionResult CheckPhoneNumber(string PhoneNumber)
        {
            var item = unitOfWork.Users.GetByPhone(PhoneNumber);
            if (item != null)
            {
                return Json(false);
            }

            return Json(true);
        }

        [HttpGet]
            public IActionResult SignIn()
            {
                return View("SignIn");
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> SignIn(UserVM model)
            {
                if (ModelState.IsValid)
                {

                AppUser appUser = mapper.Map<AppUser>(model);
                    //new AppUser();
                    //appUser.Email = model.Email;
                    //appUser.UserName = model.UserName;
                    //appUser.PasswordHash = model.Password;
                    //appUser.PhoneNumber=model.PhoneNumber;

                    //ConnectionsUser connectionsUser = new ConnectionsUser() 
                    //                        { UserId=appUser.Id, ConnectionId=""};
                   
                    //appUser.ConnectionsUserId = connectionsUser.Id;

                    IdentityResult identityResult = await userManager.CreateAsync(appUser, model.Password);
                    if (identityResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(appUser, "User");
                        await signInManager.SignInAsync(appUser, false);
                        return RedirectToAction("Index", "Home"); // <-----<===>-----> create this view
                    }
                    foreach (var item in identityResult.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }
                }
                return View("SignIn", model);
            }

            [HttpGet]
            public IActionResult LogIn()
            {
                return View("LogIn");
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> LogIn(UserVMLogin model)
            {
                if (ModelState.IsValid)
                {
                    AppUser appUser = await userManager.FindByNameAsync(model.UserName);
                    if (appUser != null)
                    {
                        //ConnectionsUser connectionsUser =new ConnectionsUser();
                        //appUser.ConnectionsUserId = connectionsUser.Id;
                        //    unitOfWork.Users.Update(appUser);
                        //    unitOfWork.Compelete();

                        bool found = await userManager.CheckPasswordAsync(appUser, model.Password);
                        if (found == true)
                        {
                            await signInManager.SignInAsync(appUser, model.RememberMe);
                            return RedirectToAction("Index", "Home");   //  ======> ======> =====>   xxxxxxxxxxxxxxxxxxxxxx
                        }
                    }
                    ModelState.AddModelError("", "Username OR Password Wrong");
                }
                return View("LogIn", model);
            }

            [HttpGet]
            public async Task<IActionResult> Logout()
            {
                //int conId = (int)unitOfWork.Users.GetCerrentUser().ConnectionsUserId!;
                //var con = unitOfWork.Connections.GetById(conId);
                //unitOfWork.Connections.Delete(con);
                //unitOfWork.Compelete();

                await signInManager.SignOutAsync();
                return View("SignIn");
            }

        }
    
}
